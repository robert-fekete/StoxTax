using StoxTax.View.Import;
using System;
using System.Globalization;

namespace StoxTax.Core.Import
{
    class NordeaTransactionParser : ITransactionParser
    {
        private readonly CultureInfo parsingCulture;

        public NordeaTransactionParser(CultureInfo parsingCulture)
        {
            this.parsingCulture = parsingCulture;
        }

        public Transaction ParseTransaction(string rawTransaction)
        {
            var lines = rawTransaction.Split("\n");
            var name = string.Empty;
            decimal marketValue = 0;
            decimal totalPrice = 0;
            foreach(var line in lines)
            {
                var parts = line.Split("\t");
                if (parts[0] == "Navn")
                {
                    name = parts[1];
                }
                else if (parts[0] == "Kursværdi")
                {
                    var value = parts[1].Split('(')[1].Split(' ')[0];
                    marketValue = decimal.Parse(value, parsingCulture);
                }
                else if (parts[0] == "Afregningsbeløb")
                {
                    var value = parts[1].Split('(')[1].Split(' ')[0];
                    totalPrice = decimal.Parse(value, parsingCulture);
                }
            }

            return new Transaction(name, marketValue, totalPrice);
        }
    }
}
