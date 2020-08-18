using System;
using System.Collections.Generic;
using System.Text;

namespace StoxTax.View.Alarms
{
    class Alarm
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string Symbol { get; set; }
        public decimal Threshold { get; set; }
        public AlarmRange Range { get; set; }
        public string Currency { get; set; }
    }
}
