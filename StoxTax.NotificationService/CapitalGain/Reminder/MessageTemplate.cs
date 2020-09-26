using HtmlAgilityPack;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace StoxTax.NotificationService.CapitalGain
{
    class MessageTemplate
    {
        public const string ValueToken = "VALUE";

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

        public IEnumerable<(string AccountName, string Value)> ParseMessage(string body)
        {
            var doc = new HtmlDocument();
            doc.LoadHtml(body);
            var accounts = doc.DocumentNode.SelectNodes("//div/table/tbody/tr")
                          .Select(n => (n.ChildNodes.First(td => td.Name == "td").InnerText.Trim(), n.ChildNodes.Last(td => td.Name == "td").InnerText));

            return accounts;
        }
    }
}
