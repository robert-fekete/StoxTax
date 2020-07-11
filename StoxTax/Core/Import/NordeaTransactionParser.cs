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
            var lines = rawTransaction.Trim().Split("\r\n");
            var dto = new TransactionDTO();
            foreach(var line in lines)
            {
                var parts = line.Split("\t");
                if (parts[0] == "Hovedordrenr.")
                {
                    dto.OrderNumber = parts[1];
                }
                else if (parts[0] == "Køb / Salg")
                {
                    switch (parts[1])
                    {
                        case "Salg":
                            dto.Type = TransactionType.Sell;
                            break;
                        case "Køb":
                            dto.Type = TransactionType.Buy;
                            break;
                        case "Udbytte":
                            dto.Type = TransactionType.Dividend;
                            break;
                        default:
                            throw new InvalidOperationException($"Invalid transaction type: '{parts[1]}'");
                    }
                }
                else if (parts[0] == "Konto")
                {
                    dto.AccountNumber = parts[1].Replace(" ", "");
                }
                else if (parts[0] == "Depot")
                {
                    dto.DepotNumber = parts[1];
                }
                else if (parts[0] == "Navn")
                {
                    dto.Name = parts[1];
                }
                else if (parts[0] == "Symbol")
                {
                    dto.Symbol = parts[1];
                }
                else if (parts[0] == "ISIN kode")
                {
                    dto.IsinCode = parts[1];
                }
                else if (parts[0] == "Børs")
                {
                    dto.StockExchange = parts[1];
                }
                else if (parts[0] == "Stk. / Nom.")
                {
                    dto.Amount = int.Parse(parts[1], parsingCulture);
                }
                else if (parts[0] == "Handelstidspunkt")
                {
                    dto.TradingTime = DateTime.Parse(parts[1], parsingCulture);
                }
                else if (parts[0] == "Valørdato")
                {
                    dto.SettlementDate = DateTime.Parse(parts[1], parsingCulture);
                }
                else if (parts[0] == "Kurs")
                {
                    dto.StockPrice = decimal.Parse(parts[1], parsingCulture);
                }
                else if (parts[0] == "Valutakurs")
                {
                    dto.ExchangeRate = decimal.Parse(parts[1], parsingCulture);
                }
                else if (parts[0] == "- heraf terminstillæg/fradrag")
                {
                    dto.Deductions = decimal.Parse(parts[1], parsingCulture);
                }
                else if (parts[0] == "Kursværdi")
                {
                    var values = parts[1].Split('(');
                    var originalValues = values[0].Trim().Split(' ');
                    dto.OriginalCurrency = originalValues[1];
                    dto.MarketValueOriginalCurrency = decimal.Parse(originalValues[0], parsingCulture);

                    var localValue = values[1].Split(' ')[0];
                    dto.MarketValue = decimal.Parse(localValue, parsingCulture);
                }
                else if (parts[0] == "Kurtage")
                {
                    var value = parts[1].Split('(')[1].Split(' ')[0];
                    dto.Brokerage = decimal.Parse(value, parsingCulture);
                }
                else if (parts[0] == "Andre omkostninger")
                {
                    dto.OtherExpenses = parts[1];
                }
                else if (parts[0] == "Afregningsbeløb")
                {
                    if (!parts[1].Contains('('))
                    {
                        // For dividends, there are two Afregningsbeløb with the same value. We skip the first instance, 
                        // since that doesn't contain the original currency
                        continue;
                    }
                    var values = parts[1].Split('(');
                    var originalValue = values[0].Trim().Split(' ')[0];
                    dto.TotalPriceOriginalCurrency = decimal.Parse(originalValue, parsingCulture);

                    var localValue = values[1].Split(' ')[0];
                    dto.TotalPrice = decimal.Parse(localValue, parsingCulture);
                }
                else if (parts[0] == "Vedhængende rente")
                {
                    var values = parts[1].Split('(');
                    var originalValues = values[0].Trim().Split(' ');
                    dto.OriginalCurrency = originalValues[1];
                    dto.InterestRateOriginalCurrency = decimal.Parse(originalValues[0], parsingCulture);

                    var localValue = values[1].Split(' ')[0];
                    dto.InterestRate = decimal.Parse(localValue, parsingCulture);

                    // We also set the Brokerage to 0 (brokerage is not present in the table in this case)
                    dto.Brokerage = 0;
                }
                else if (parts[0] == "Antal rentedage")
                {
                    var value = parts[1].Split(' ')[0];
                    dto.TotalInterestDays = int.Parse(value, parsingCulture);
                }
                else
                {
                    throw new InvalidOperationException($"Invalid property: '{line}'");
                }
            }

            return dto.ToTransaction();
        }
    }
}
