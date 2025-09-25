using Google.Protobuf;
using MySql.Data.MySqlClient;
using SocketGameProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using WebServer.DAO;
using WebServer.Tool;

namespace WebServer.Servers
{
    public class UserInfo
    {
        public string UserName { get; set; }
        public int HP { get; set; }
        public PosPack Pos { get; set; }
    }
    internal class Client
    {
        private Socket udpClient;
        private EndPoint remoteEP;
        
        private Socket socket;
        private Message message;
        private UserData userData;
        private Server server;
        private MySqlConnection sqlConnection;
        public string UserName { get; set; }//当前客户端的玩家的用户名
        public Room GetRoom { get; set; }//当前客户端加入的房间类
        public UserInfo GetUserInfo { get; set; }
        private string connectionStr = "Server=localhost;Database=sys;Data Source=127.0.0.1;" +
    "Password=123456;Pooling=false;Port=3306;User ID=root;CharSet=utf8;";
        public UserData GetUserData => userData;
        public Client(Socket socket,Server server)
        {
            this.socket = socket;
            message = new Message();
            userData = new UserData();
            GetUserInfo = new UserInfo();
            StartReceive();
            this.server = server;
            ConnectMysql();
        }
        private void StartReceive()
        {
            socket.BeginReceive(message.Buffer,message.CurrentIndex,message.RemainSize, SocketFlags.None, ReceiveCallback, null);
        }

        private void ReceiveCallback(IAsyncResult ar)
        {
            try
            {
                if (socket == null||!socket.Connected) return;
                int len = socket.EndReceive(ar);
                if (len == 0) return;
                message.ReadBuffer(len,(pack)=>
                {
                    HandleResponse(pack);
                });
                StartReceive();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void HandleResponse(MainPack pack)
        {
            server.HandleRequest(pack,this);
        }

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="pack"></param>
        public void Send(MainPack pack)
        {
            //处理数据打包
            byte[]bytes=Message.PackData(pack);
            socket.Send(bytes);
        }  
        /// <summary>
        /// 注册
        /// </summary>
        public bool LogOn( MainPack pack)
        {
            return GetUserData.Logon(pack,sqlConnection);
        }
        public bool Login(MainPack pack)
        {
            return GetUserData.Login(pack, sqlConnection);
        }
        /// <summary>
        /// 连接数据库
        /// </summary>
        private void ConnectMysql()
        {
            try
            {
                sqlConnection = new MySqlConnection(connectionStr);
                //开启连接
                sqlConnection.Open();
            }
            catch
            {
                Console.WriteLine("数据库连接失败");
            }
        }
        public void Close()
        {
            if(GetRoom!=null)
            {
                GetRoom.Exit(server,this);
            }
            server.RemoveClient(this);
            socket.Shutdown(SocketShutdown.Both);
            socket.Close();
            sqlConnection.Close();
        }
    }
}
