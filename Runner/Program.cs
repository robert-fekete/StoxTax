using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Runner
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var directSql = new DirectSql("E:\\StoxTax\\Data_Debug.db");

            using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(40)))
            {
                var transactions = await directSql.ExecuteQueryAsync<string>("Select id, blob from t_Transaction", tokenSource.Token);
                var depots = transactions.Select(t => t.Item2.Split("DepotNumber\":\"")[1].Split('"')[0]).Distinct();
                foreach(var depot in depots)
                {
                    Console.WriteLine(depot);
                }
                //foreach(var t in transactions)
                //{
                //    Console.WriteLine($"{t.Item1} = {t.Item2}");
                //    var newBlob = t.Item2.Replace("275712", "0000 275 712").Replace("681656", "6292 765 825");
                //    await directSql.ExecuteNonQueryAsync($"UPDATE t_Transaction SET Blob='{newBlob}' WHERE ID={t.Item1}", tokenSource.Token);
                //}
            }
        }
    }
}
