using System;

namespace StoxTax.Apis.Ping
{
    public class StartTimeProvider
    {
        public StartTimeProvider()
        {
            StartTime = DateTime.Now;
        }

        public DateTime StartTime { get; }
    }
}
