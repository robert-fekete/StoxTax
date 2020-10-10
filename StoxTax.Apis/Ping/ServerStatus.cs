using System;

namespace StoxTax.Apis.Ping
{
    public class ServerStatus
    {
        private ServerStatus(bool isOnline, DateTime startTime = default)
        {
            StartTime = startTime;
            IsOnline = isOnline;
        }

        public DateTime StartTime { get; }
        public bool IsOnline { get; }

        public static ServerStatus CreateOffline()
        {
            return new ServerStatus(false);
        }

        public static ServerStatus CreateOnline(DateTime startTime)
        {
            return new ServerStatus(true, startTime);
        }
    }
}
