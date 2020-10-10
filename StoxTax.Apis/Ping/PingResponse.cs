using System;

namespace StoxTax.Apis.Ping
{
    partial class PingResponse
    {
        public PingResponse(DateTime startTime)
        {
            DateSerialized = startTime.ToString();
        }

        public DateTime Date
        {
            get => DateTime.Parse(DateSerialized);
        }
    }
}
