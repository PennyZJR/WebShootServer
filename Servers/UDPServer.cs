using SocketGameProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using WebServer.Controller;

namespace WebServer.Servers
{
    internal class UDPServer
    {
        private Socket udpServer;
        private IPEndPoint bindEP;//本地监听ip
        EndPoint remoteEP;//远程ip

        private Server server;
        private ControllerManager controllerManager;
        private byte[] buffer = new byte[1024];
        private Thread receiveThread;
        public UDPServer(int port, Server server, ControllerManager controllerManager)
        {
            this.server = server;
            this.controllerManager = controllerManager;
            udpServer = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            bindEP = new IPEndPoint(IPAddress.Parse("127.0.0.1"), port);
            udpServer.Bind(bindEP);
            remoteEP = (EndPoint)bindEP;//只是为了初始化
            receiveThread = new Thread(ReceiveMsg);
            receiveThread.Start();
            Console.WriteLine("UDP服务器已启动");
        }
        ~UDPServer()
        {
            receiveThread?.Abort();
            receiveThread = null;
        }
        private void ReceiveMsg()
        {
            while(true)
            {
                int len=udpServer.ReceiveFrom(buffer, ref remoteEP);
                MainPack pack= (MainPack)MainPack.Descriptor.Parser.ParseFrom(buffer, 0, len);
                HandleRequest(pack, remoteEP);
            }
        }

        private void HandleRequest(MainPack pack, EndPoint remoteEP)
        {
            ///Client client=server.GetClientByUserName(pack.);
        }
    }
    }
