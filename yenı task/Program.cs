namespace yenı_task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Store store = new Store();
            while (true)
            {
                Console.WriteLine("1. Elave et, 2. Filterle (Type), 0. Cixis");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    try
                    {
                        Console.Write("Ad: "); string name = Console.ReadLine();
                        Console.Write("Qiymet: "); double pr = double.Parse(Console.ReadLine());
                        Console.Write("Tip (0-Baker, 1-Drink, 2-Meat, 3-Diary): ");
                        ProductType type = (ProductType)int.Parse(Console.ReadLine());

                        store.AddProduct(new Product(name, pr, type));
                        Console.WriteLine("Ugurlu!");
                    }
                    catch (Exception ex) { Console.WriteLine(ex.Message); }
                }
                else if (choice == "2")
                {
                    Console.Write("Tip (reqem): ");
                    ProductType t = (ProductType)int.Parse(Console.ReadLine());
                    foreach (var p in store.FilterProductsByType(t))
                        Console.WriteLine($"{p.No}. {p.Name} - {p.Price}AZN");
                }
                else if (choice == "0") break;
            }
        }

    }

    public class PriceMustBeGreaterThanZeroException : Exception
    {
        public PriceMustBeGreaterThanZeroException() : base("Qiymet 0-dan boyuk olmalidir!") { }
    }

    public enum ProductType { Baker, Drink, Meat, Diary }

    public class Product
    {
        private static int _count;
        public int No { get; }
        public string Name { get; set; }
        public ProductType Type { get; set; }
        private double _price;

        public double Price
        {
            get => _price;
            set => _price = value > 0 ? value : throw new PriceMustBeGreaterThanZeroException();
        }

        public Product(string name, double price, ProductType type)
        {
            No = ++_count;
            Name = name;
            Price = price;
            Type = type;
        }
    }
    public class Store
    {
        public List<Product> Products = new List<Product>();

        public void AddProduct(Product p) => Products.Add(p);

        public void RemoveProductByNo(int no) => Products.RemoveAll(p => p.No == no);

        public Product GetProduct(int? no) => Products.Find(p => p.No == no);

        public Product[] FilterProductsByType(ProductType t) => Products.Where(p => p.Type == t).ToArray();

        public List<Product> FilterProductByName(string s) => Products.Where(p => p.Name.Contains(s)).ToList();
    }




}
