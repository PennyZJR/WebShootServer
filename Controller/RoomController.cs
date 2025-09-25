using SocketGameProtocol;
using WebServer.Servers;
using ZstdSharp.Unsafe;
namespace WebServer.Controller
{
    internal class RoomController : BaseController
    {
        public RoomController()
        {
            requestCode = RequestCode.Room;
        }
        public MainPack CreateRoom(Server server, Client client, MainPack pack)
        {
            pack = server.CreateRoom(client, pack);
            return pack;
        }
        public MainPack FindRoom(Server server, Client client, MainPack pack)
        {
            return server.FindRoom();
        }
        public MainPack JoinRoom(Server server, Client client, MainPack pack)
        {
            return server.JoinRoom(client, pack);
        }
        public MainPack Exit(Server server, Client client, MainPack pack)
        {
            return server.ExitRoom(client, pack);
        }
        public MainPack Chat(Server server, Client client, MainPack pack)
        {
            server.Chat(client, pack);
            return null;
        }
        public MainPack StartGame(Server server, Client client, MainPack pack)
        {
            pack.ReturnCode=client.GetRoom.StartGame(client);
            return pack;
        }
    }
}
