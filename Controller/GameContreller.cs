using SocketGameProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebServer.Servers;

namespace WebServer.Controller
{
    internal class GameContreller:BaseController
    {
        public GameContreller()
        {
            requestCode = RequestCode.Game;
        }
        public MainPack Starting(Server server,Client client,MainPack pack)
        {
            return null;
        }
        public MainPack StateUpdate(Server server, Client client, MainPack pack)
        {
            return null;
        }
        public MainPack ExitGame(Server server, Client client, MainPack pack)
        {
            client.GetRoom.ExitGame(client);
            return null;
        }

        public MainPack UpdatePos(Server server, Client client, MainPack pack)
        {
            client.GetRoom.BroadCast(client, pack);
            return null;
        }
        public MainPack Fire(Server server, Client client, MainPack pack)
        {
            client.GetRoom.BroadCast(client, pack);
            return null;
        }
        public MainPack UpdateHp(Server server, Client client, MainPack pack)
        {
            client?.GetRoom?.BroadCast(client, pack);
            return null;
        }
    }
}
