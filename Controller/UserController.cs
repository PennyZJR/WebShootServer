using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SocketGameProtocol;
using WebServer.Servers;
namespace WebServer.Controller
{
    internal class UserController:BaseController
    {
        public UserController()
        {
            requestCode = RequestCode.User;
        }
        /// <summary>
        /// 注册
        /// </summary>
        /// <returns></returns>
        public MainPack Logon(Server server,Client client,MainPack pack)
        {
            if (client.LogOn( pack))
            {
                pack.ReturnCode = ReturnCode.Success;
            }
            else
                pack.ReturnCode = ReturnCode.Fail;
            return pack;
        }
        /// <summary>
        /// 登录
        /// </summary>
        /// <returns></returns>
        public MainPack Login(Server server,Client client,MainPack pack)
        {
            if (client.Login(pack))
            {
                pack.ReturnCode = ReturnCode.Success;
                client.UserName = pack.LoginPack.UserName;
                client.GetUserInfo.UserName = pack.LoginPack.UserName;
            }
            else
                pack.ReturnCode = ReturnCode.Fail;
            return pack;
        }
    }
}
