using System;

namespace StoxTax.View.Overview
{
    class OverviewMenuViewModel
    {
        public DateTime? UptimeDate => DateTime.Now;
        public bool IsServerUp => UptimeDate.HasValue;
    }
}
