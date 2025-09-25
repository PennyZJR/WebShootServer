using Google.Protobuf.Collections;
using SocketGameProtocol;

namespace WebServer.Servers
{
    internal class Room
    {
        private RoomPack roomInfo;
        private List<Client> clientList = new List<Client>();//房间内的客户端列表
        private CancellationTokenSource _gameStartCts;//游戏开始任务的取消令牌
        private Server server;
        public RoomPack GetRoomInfo
        {
            get
            {
                roomInfo.NowPlayerNum = clientList.Count;
                return roomInfo;//返回房间信息
            }
        }
        public Room(Client client, RoomPack roomPack,Server server)
        {
            roomInfo = roomPack;
            client.GetRoom = this;
            clientList.Add(client);
            this.server = server;
        }
        /// <summary>
        /// 得到玩家信息
        /// </summary>
        /// <returns></returns>
        public RepeatedField<PlayerPack> GetPlayersInfo()
        {
            RepeatedField<PlayerPack> packs = new RepeatedField<PlayerPack>();
            foreach (Client client in clientList)
            {
                PlayerPack pack = new PlayerPack();
                pack.PlayerName = client.UserName;
                packs.Add(pack);
            }
            return packs;
        }
        /// <summary>
        /// 广播消息
        /// </summary>
        /// <param name="client">不进行广播的客户端</param>
        /// <param name="pack"></param>
        public void BroadCast(Client client, MainPack pack)
        {
            foreach (Client c in clientList)
            {
                if (c.Equals(client))
                {
                    continue;
                }
                c.Send(pack);
            }
        }
        public void Join(Client client)
        {
            clientList.Add(client);
            if(clientList.Count==roomInfo.MaxPlayerNum)
            {
                roomInfo.RoomStatus = 1;//房间满员
            }
            client.GetRoom = this;
            MainPack pack=new MainPack();
            pack.ActionCode = ActionCode.PlayerList;
            pack.PlayerPacks.Clear();
            pack.PlayerPacks.AddRange(GetPlayersInfo());
            BroadCast(client, pack);
        }
        public void Exit(Server server,Client client)
        {
            MainPack pack=new MainPack();
            if (client == clientList[0])//房主退出
            {
                client.GetRoom = null;
                pack.ActionCode = ActionCode.Exit;
                BroadCast(client, pack);
                server.RemoveRoom(this);
                //房主退出时会解散房间，取消倒计时
                CancelGameStart();
                return;
            }
            clientList.Remove(client);
            roomInfo.RoomStatus = 0;//有人离开房间一定未满员
            client.GetRoom = null;
            pack.ActionCode = ActionCode.PlayerList;
            pack.PlayerPacks.Clear();
            pack.PlayerPacks.AddRange(GetPlayersInfo());
            //当前客户端直接返回上一级界面，通知其他客户端更新房间玩家列表信息
            BroadCast(client, pack);
        }
        public ReturnCode StartGame(Client client)
        {
            if(client!=clientList[0])
            {
                return ReturnCode.Fail;//不是房主不能启动游戏
            }
            _gameStartCts =new CancellationTokenSource();
            CancellationToken token=_gameStartCts.Token;
            Task.Run(() =>
            {
                try
                {
                    MainPack startPack = new MainPack();
                    startPack.ActionCode = ActionCode.Chat;
                    startPack.Str = "房主已启动游戏...";
                    BroadCast(null, startPack);
                    //Thread.Sleep(1000);
                    for (int i = 5; i >= 1; i--)
                    {
                        token.ThrowIfCancellationRequested();
                        MainPack countdownPack=new MainPack();
                        countdownPack.ActionCode = ActionCode.Chat;
                        countdownPack.Str = $"游戏将在{i}秒后开始";
                        BroadCast(null, countdownPack);
                        Thread.Sleep(1000);
                    }
                    //游戏正式开始的逻辑
                    MainPack gameStartPack=new MainPack();
                    gameStartPack.ActionCode = ActionCode.Starting;
                    foreach(Client c in clientList)
                    {
                        PlayerPack playerPack=new PlayerPack();
                        c.GetUserInfo.HP=100;
                        playerPack.PlayerName = c.GetUserInfo.UserName;
                        playerPack.PlayerHp = c.GetUserInfo.HP;
                        gameStartPack.PlayerPacks.Add(playerPack);
                    }
                    BroadCast(null, gameStartPack);
                }
                catch (OperationCanceledException)
                {
                    Console.WriteLine("游戏开始倒计时被取消");
                }
                finally
                {
                    _gameStartCts?.Dispose();
                    _gameStartCts = null;
                }
            },token);
            return ReturnCode.Success;
        }
        /// <summary>
        /// 取消游戏开始倒计时
        /// </summary>
        private void CancelGameStart()
        {
            if(_gameStartCts!=null&&!_gameStartCts.IsCancellationRequested)
            {
                _gameStartCts.Cancel();
            }
        }
        public void ExitGame(Client client)
        {
            MainPack pack=new MainPack();
            if (client == clientList[0])
            {
                //房主退出游戏
                pack.ActionCode = ActionCode.ExitGame;
                pack.Str = "ExitGame";
                BroadCast(client, pack);
                server.RemoveRoom(this);
                return;
            }
            else
            {
                //其他成员退出
                pack.ActionCode=ActionCode.UpdateCharacterList;
                clientList.Remove(client);
                roomInfo.RoomStatus = 0;//有人离开房间一定未满员
                client.GetRoom = null;
                foreach (Client c in clientList)
                {
                    PlayerPack playerPack = new PlayerPack();
                    playerPack.PlayerHp=c.GetUserInfo.HP;
                    playerPack.PlayerName = c.GetUserInfo.UserName;
                    pack.PlayerPacks.Add(playerPack);
                }
                pack.RoomPacks.Clear();
                pack.RoomPacks.AddRange(server.GetAllRoom());
                pack.Str = client.GetUserInfo.UserName;//传递退出玩家的用户名
                BroadCast(client, pack);
            }
        }
    }
}
