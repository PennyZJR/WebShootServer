using SocketGameProtocol;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using WebServer.Servers;

namespace WebServer.Controller
{
    internal class ControllerManager
    {
        private Server server;
        private Dictionary<RequestCode, BaseController> controlDic = new();
        public ControllerManager(Server server)
        {
            this.server = server;
            UserController userController = new UserController();
            RoomController roomController = new RoomController();
            GameContreller gameContreller = new GameContreller();
            controlDic.Add(userController.RequestCode, userController);
            controlDic.Add(roomController.RequestCode, roomController);
            controlDic.Add(gameContreller.RequestCode, gameContreller);
        }
        /// <summary>
        /// 处理得到的消息体
        /// </summary>
        /// <param name="pack"></param>
        public void HandleRequest(MainPack pack,Client client)
        {
            if(controlDic.TryGetValue(pack.RequestCode,out BaseController baseController))
            {
                Console.WriteLine("ControllerManager处理请求");
                string actionName=pack.ActionCode.ToString();
                MethodInfo mInfo=baseController.GetType().GetMethod(actionName);
                if (mInfo == null)
                {
                    Console.WriteLine("没有找到对应的方法" + actionName);
                    return;
                }
                object[] objs = new object[] { server, client, pack };
                object returnObj = mInfo?.Invoke(baseController, objs);
                if(returnObj!=null)
                {
                    //给客户端返回数据
                    client?.Send(returnObj as MainPack);
                    Console.WriteLine("发给客户端数据");
                }
            }
            else
            {
                Console.WriteLine("没有找到对应的Controller"+pack.RequestCode.ToString());
            }
        }
    }
}
