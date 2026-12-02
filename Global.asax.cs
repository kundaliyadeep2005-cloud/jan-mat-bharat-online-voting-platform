using System;
using System.IO;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;

namespace janmatbharat
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // Application State: initialize visit counters
            Application["TotalVisits"] = 0;
            Application["OnlineUsers"] = 0;

            // Event Subscription: log every cast vote to App_Data/VoteLog.txt
            Db.OnVoteCast += LogVoteCast;
        }

        void Session_Start(object sender, EventArgs e)
        {
            // Application State: thread-safe increment with Lock/UnLock
            Application.Lock();
            Application["TotalVisits"] = Convert.ToInt32(Application["TotalVisits"] ?? 0) + 1;
            Application["OnlineUsers"] = Convert.ToInt32(Application["OnlineUsers"] ?? 0) + 1;
            Application.UnLock();
        }

        void Session_End(object sender, EventArgs e)
        {
            // Application State: thread-safe decrement when session expires
            Application.Lock();
            int online = Convert.ToInt32(Application["OnlineUsers"] ?? 0);
            Application["OnlineUsers"] = online > 0 ? online - 1 : 0;
            Application.UnLock();
        }

        // Event Handler: appends vote audit line to App_Data/VoteLog.txt
        private void LogVoteCast(int userId, string partyShortName)
        {
            string logPath = HttpContext.Current.Server.MapPath("~/App_Data/VoteLog.txt");
            Directory.CreateDirectory(Path.GetDirectoryName(logPath));
            string line = string.Format("{0:yyyy-MM-dd HH:mm:ss} Vote cast by user {1} ({2}){3}",
                DateTime.Now, userId, partyShortName, Environment.NewLine);
            File.AppendAllText(logPath, line);
        }
    }
}
