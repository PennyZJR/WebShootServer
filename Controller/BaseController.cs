using SocketGameProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebServer.Controller
{
    internal abstract class BaseController
    {
        protected RequestCode requestCode=RequestCode.RequestNone;
        public RequestCode RequestCode => requestCode;
    }
}
