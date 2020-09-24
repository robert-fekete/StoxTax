using System;

namespace StoxTax.Apis.CapitalData
{
    public partial class CapitalData
    {
        public DateTime Date
        {
            get => DateTime.Parse(DateSerialized);
            set
            {
                DateSerialized = value.ToString();
            }
        }
    }
}
