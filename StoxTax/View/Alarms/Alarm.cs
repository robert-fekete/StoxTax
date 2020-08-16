using System;
using System.Collections.Generic;
using System.Text;

namespace StoxTax.View.Alarms
{
    class Alarm
    {
        public long ID { get; set; }
        public string Name { get; internal set; }
        public string Symbol { get; internal set; }
        public decimal Threshold { get; internal set; }
        public AlarmRange Range { get; internal set; }
        public string Currency { get; internal set; }
    }
}
