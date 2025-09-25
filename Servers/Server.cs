using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using WebServer.Controller;
using MySql.Data.MySqlClient;
using WebServer.DAO;
using SocketGameProtocol;
using Google.Protobuf.Collections;
namespace WebServer.Servers
{
    /// <summary>
    /// 用来监听客户端
    /// </summary>
    internal class Server
    {
        private Socket socket;
        /// <summary>
        /// 监听的客户端列表
        /// </summary>
        private List<Client> clientList = new List<Client>();
        /// <summary>
        /// 所有的房间列表
        /// </summary>
        private List<Room> roomList = new List<Room>();
        /// <summary>
        /// 控制器管理器
        /// </summary>
        private ControllerManager controllerManager;
        public Server(int port)
        {
            controllerManager = new ControllerManager(this);
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            socket.Bind(new IPEndPoint(IPAddress.Parse("127.0.0.1"), port));
            socket.Listen(10);
            StartAccept();
        }
        private void StartAccept()
        {
            socket.BeginAccept(AcceptCallback, null);
        }

        private void AcceptCallback(IAsyncResult ar)
        {
            Socket client = socket.EndAccept(ar);
            clientList.Add(new Client(client, this));
            StartAccept();
        }

        /// <summary>
        /// 登录
        /// </summary>
        public void Login()
        {

        }
        public void HandleRequest(MainPack pack, Client client)
        {
            Console.WriteLine("Server处理请求");
            controllerManager.HandleRequest(pack, client);
        }

        internal void RemoveClient(Client client)
        {
            if (clientList.Contains(client))
            {
                client.Close();
                clientList.Remove(client);
            }
        }
        public MainPack CreateRoom(Client client, MainPack pack)
        {
            try
            {
                //客户端发来的消息把想要创建房间的信息放在了RoomPack的第一个位置
                Room room = new Room(client, pack.RoomPacks[0],this);
                roomList.Add(room);
                pack.PlayerPacks.Clear();
                pack.PlayerPacks.AddRange(room.GetPlayersInfo());
                pack.ReturnCode = ReturnCode.Success;
                return pack;
            }
            catch
            {
                pack.ReturnCode = ReturnCode.Fail;
                return pack;
            }
        }
        /// <summary>
        /// 提供给外部获取所有房间信息的方法
        /// </summary>
        /// <returns></returns>
        public RepeatedField<RoomPack> GetAllRoom()
        {
            RepeatedField<RoomPack> packs = new RepeatedField<RoomPack>();
            foreach (Room room in roomList)
            {
                packs.Add(room.GetRoomInfo);
            }
            return packs;
        }
        public MainPack FindRoom()
        {
            MainPack pack = new MainPack();
            pack.ActionCode = ActionCode.FindRoom;
            try
            {
                if (roomList.Count == 0)
                {
                    pack.ReturnCode = ReturnCode.NoRoom;
                    return pack;
                }
                foreach (Room room in roomList)
                {
                    pack.ActionCode = ActionCode.FindRoom;
                    pack.RoomPacks.Add(room.GetRoomInfo);
                }
                pack.ReturnCode = ReturnCode.Success;
            }
            catch
            {
                pack.ReturnCode = ReturnCode.Fail;
            }
            return pack;
        }
        public MainPack JoinRoom(Client client, MainPack pack)
        {
            foreach (Room room in roomList)
            {
                if (room.GetRoomInfo.RoomStatus == 0)
                {
                    //可以加入房间
                    room.Join(client);
                    pack.RoomPacks.Add(room.GetRoomInfo);
                    pack.PlayerPacks.Clear();
                    pack.PlayerPacks.AddRange(room.GetPlayersInfo());
                    pack.ReturnCode = ReturnCode.Success;
                    return pack;
                }
                else
                {
                    //不可加入
                    pack.ReturnCode = ReturnCode.Fail;
                    return pack;
                }
            }
            //没有房间
            pack.ReturnCode = ReturnCode.NoRoom;
            return pack;
        }
        public MainPack ExitRoom(Client client, MainPack pack)
        {
            if (client.GetRoom == null)
            {
                pack.ReturnCode = ReturnCode.Fail;
                return pack;
            }
            client.GetRoom.Exit(this,client);
            pack.ReturnCode = ReturnCode.Success;
            return pack;
        }
        public void RemoveRoom(Room room)
        {
            if (roomList.Contains(room))
            {
                roomList.Remove(room);
            }
        }
        public void Chat(Client client,MainPack pack)
        {
            pack.Str=client.UserName+":"+pack.Str;
            client.GetRoom.BroadCast(client, pack);
        }
    }
}
