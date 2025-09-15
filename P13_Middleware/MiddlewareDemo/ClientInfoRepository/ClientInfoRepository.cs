using MiddlewareDemo.Models;
using System.Xml.Linq;

namespace MiddlewareDemo.ClientInfoRepository
{
    public class ClientInfoRepository : IClientInfoRepository
    {

        private Dictionary<String, ClientInfo> _clientInfos = new Dictionary<string, ClientInfo>
        {
            {"123", new ClientInfo{Id = 1, Name = "haha"} },
            {"456", new ClientInfo{Id = 2, Name = "huhu"} },
            {"789", new ClientInfo{Id = 3, Name = "hihi"} }
        };
        public ClientInfo? GetClientInfo(string apiKey)
        {
            if (_clientInfos.ContainsKey(apiKey))
            {
                return _clientInfos[apiKey];
            }
            return null;
        }
    }
}
