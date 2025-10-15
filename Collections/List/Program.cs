using System.Collections;

namespace List {
    internal class Program
    {
        private static void Main(string[] args)
        {
            ArrayList products= new ArrayList();

            products.Add(new Product("Hairband", "HT123", DateTime.Parse("2017-02-10"), 800));
            products.Add(new Product("Straightner", "HS101", DateTime.Parse("2018-04-11"), 250));
            products.Add(new Product("Soap box", "SP220", DateTime.Parse("2019-05-13"), 100));
            products.Add(new Product("Steel Box", "SB231", DateTime.Parse("2008-08-01"), 250));
            products.Add(new Product("Rope", "RP240", DateTime.Parse("2009-03-03"), 100));

            Console.WriteLine(String.Format("{0,-15}{1,-15}{2,-15}{3,-15}", "Product Name", "Serial Number", "Purchase Date", "Purchase Cost"));
            foreach (Product p in products)
            {
                Console.WriteLine(p.ToString());
            }
        }
    }
}