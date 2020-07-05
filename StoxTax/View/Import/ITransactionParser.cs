using StoxTax.Core;

namespace StoxTax.View.Import
{
    interface ITransactionParser
    {
        Transaction ParseTransaction(string rawTransaction);
    }
}
