using HtmlAgilityPack;
namespace WebScraperDemo
{

    class Program
    {
        static void Main(string[] args)
        {
            string url = "https://example.com";

            HtmlWeb web = new HtmlWeb();
            HtmlDocument doc = web.Load(url);

            // مثال: جيب كل العناوين h2
            var headers = doc.DocumentNode.SelectNodes("//h2");

            if (headers != null)
            {
                foreach (var h in headers)
                    Console.WriteLine(h.InnerText.Trim());
            }
        }
    }

}
