using HtmlAgilityPack;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using StoxTax.NotificationService.CapitalGain.Database;
using System;
using StoxTax.Apis.CapitalGain;

namespace StoxTax.NotificationService.CapitalGain
{
    class MessageTemplate
    {
        private const string ValueToken = "VALUE";

        public string CreateMessage(IEnumerable<string> accounts)
        {
            var builder = new StringBuilder();
            builder.AppendLine("<html>");
            builder.AppendLine("\t<body>");
            builder.AppendLine("\t\t<table border='1'>");

            foreach(var account in accounts)
            {
                builder.AppendLine("\t\t\t<tr>");
                builder.AppendLine("\t\t\t\t<td>");
                builder.AppendLine($"\t\t\t\t\t{account}");
                builder.AppendLine("\t\t\t\t</td>");
                builder.AppendLine($"\t\t\t\t<td>{ValueToken}</td>");
                builder.AppendLine("\t\t\t</tr>");
            }

            builder.AppendLine("\t\t</table>");
            builder.AppendLine("\t</body>");
            builder.AppendLine("</html>");

            return builder.ToString();
        }

        public IEnumerable<CapitalData> ParseMessage(string body)
        {
            var doc = new HtmlDocument();
            doc.LoadHtml(body);
            var accounts = doc.DocumentNode.SelectNodes("//div/table/tbody/tr")
                          .Select(n => new CapitalData(n.ChildNodes.First(td => td.Name == "td").InnerText.Trim(),
                                                       int.Parse(n.ChildNodes.Last(td => td.Name == "td").InnerText),
                                                       DateTime.Today));

            return accounts;
        }
    }
}
