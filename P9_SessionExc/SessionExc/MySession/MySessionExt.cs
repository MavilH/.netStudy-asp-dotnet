
namespace SessionExc.MySession
{
    public static class MySessionExt
    {
        private const string SessionIdCookieName = "MY_SESSION_ID";
        public static ISession GetSession(this HttpContext context)
        {
            string sessionId = context.Request.Cookies[SessionIdCookieName];
            if (IsSEssionIdFormatValid(sessionId))
            {
                var session = context.RequestServices.GetRequiredService<IMySessionStorage>().Get(sessionId!);
                //sessionId! là cam đoan session
                //không thể null tại đó
                context.Response.Cookies.Append(SessionIdCookieName, session.Id);
                return session;
            }
            else
            {
                var session = context.RequestServices.GetRequiredService<IMySessionStorage>().Create();
                context.Response.Cookies.Append(SessionIdCookieName, session.Id);
                return session; 
            }
            

                
        }

        private static bool IsSEssionIdFormatValid(string? sessionId)
        {
            return !string.IsNullOrEmpty(sessionId) && Guid.TryParse(sessionId, out var _);
        }
    }
}
