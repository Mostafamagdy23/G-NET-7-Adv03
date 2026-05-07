namespace ConsoleApp12
{
    internal class Program
    {
        static void Main(string[] args)
        { 
        }

      

        #region Product Model
        public class Product
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Category { get; set; }
            public double Price { get; set; }
            public int Stock { get; set; }

            public Product(int id, string name, string category, double price, int stock)
            {
                Id = id;
                Name = name;
                Category = category;
                Price = price;
                Stock = stock;
            }
        }
        #endregion

        #region Product Catalog
        public static class ProductCatalog
        {
            public static List<Product> GetProducts() => new List<Product>
        {
            new Product(1,  "Laptop",        "Electronics", 1200, 15),
            new Product(2,  "Phone",         "Electronics",  800, 30),
            new Product(3,  "T-Shirt",       "Clothing",      25, 100),
            new Product(4,  "Jeans",         "Clothing",      60,  50),
            new Product(5,  "Headphones",    "Electronics",   80,  20),
            new Product(6,  "Running Shoes", "Clothing",      90,  35),
            new Product(7,  "Tablet",        "Electronics",  400,   0),
            new Product(8,  "Jacket",        "Clothing",     150,  10),
        };
        }
        #endregion


        internal class Pro
        {
            static void Main(string[] args)
            {
                List<Product> products = ProductCatalog.GetProducts();

                RunTask01(products);
                RunTask03(products);
            }

            // ═════════════════════════════════════════════════════════════════════
            #region Task 01 – Smart Product Search (Func<Product, bool> delegate)
            // We use a single generic SearchProducts method that accepts a
            // Func<Product, bool> delegate. This lets the *caller* decide the
            // filter at the call site via a lambda — the method itself never needs
            // to change when new filter types are required (Open/Closed Principle).
            // ═════════════════════════════════════════════════════════════════════

            static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
            {
                // Func<Product, bool>: takes a Product, returns true/false.
                // We iterate and collect every product that satisfies the predicate.
                List<Product> result = new List<Product>();
                foreach (var p in products)
                    if (filter(p)) result.Add(p);
                return result;
            }

            static void RunTask01(List<Product> products)
            {
                Console.WriteLine("=== Task 01: Smart Product Search ===\n");

                // Search 1 – All Electronics
                Console.WriteLine("--- Electronics ---");
                foreach (var p in SearchProducts(products, p => p.Category == "Electronics"))
                    Console.WriteLine($"  {p.Name} | ${p.Price} | Stock: {p.Stock}");

                // Search 2 – Products cheaper than $50
                Console.WriteLine("\n--- Products cheaper than $50 ---");
                foreach (var p in SearchProducts(products, p => p.Price < 50))
                    Console.WriteLine($"  {p.Name} | ${p.Price}");

                // Search 3 – Products in stock (Stock > 0)
                Console.WriteLine("\n--- In Stock Products ---");
                foreach (var p in SearchProducts(products, p => p.Stock > 0))
                    Console.WriteLine($"  {p.Name} | Stock: {p.Stock}");

                // Search 4 – Clothing products under $100
                Console.WriteLine("\n--- Clothing under $100 ---");
                foreach (var p in SearchProducts(products, p => p.Category == "Clothing" && p.Price < 100))
                    Console.WriteLine($"  {p.Name} | ${p.Price}");

                Console.WriteLine();
            }
            #endregion

            // ═════════════════════════════════════════════════════════════════════
            #region Task 03 – Custom Report Generator (Action / Func / Predicate)
            // ═════════════════════════════════════════════════════════════════════

            #region Task 03.1 – PrintReport (Action<Product>)
            // Action<Product>: built-in delegate that takes a Product and returns void.
            // Perfect here because printing is a side-effect with no return value.
            static void PrintReport(List<Product> products, Action<Product> action)
            {
                foreach (var p in products)
                    action(p);
            }
            #endregion

            #region Task 03.2 – TransformProducts (Func<Product, TResult>)
            // Func<Product, string>: built-in delegate that maps a Product to a string.
            // Ideal for projections — converts each product into a new shape without
            // modifying the original list.
            static List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
            {
                List<string> result = new List<string>();
                foreach (var p in products)
                    result.Add(transform(p));
                return result;
            }
            #endregion

            #region Task 03.3 – FilterProducts (Predicate<Product>)
            // Predicate<T>: built-in delegate equivalent to Func<T, bool>.
            // Semantically clearer when the sole purpose is a true/false test.
            static List<Product> FilterProducts(List<Product> products, Predicate<Product> match)
            {
                List<Product> result = new List<Product>();
                foreach (var p in products)
                    if (match(p)) result.Add(p);
                return result;
            }
            #endregion

            static void RunTask03(List<Product> products)
            {
                Console.WriteLine("=== Task 03: Custom Report Generator ===\n");

                // ── Scenario 1: Short Report ──────────────────────────────────
                Console.WriteLine("--- Scenario 1: Short Report ---");
                PrintReport(products, p => Console.WriteLine($"  {p.Name} - ${p.Price}"));

                // ── Scenario 2: Detailed Report ───────────────────────────────
                Console.WriteLine("\n--- Scenario 2: Detailed Report ---");
                PrintReport(products, p =>
                    Console.WriteLine($"  [{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));

                // ── Scenario 3: Summary List ──────────────────────────────────
                Console.WriteLine("\n--- Scenario 3: Summary List ---");
                var summaries = TransformProducts(products, p => $"{p.Name} (${p.Price})");
                foreach (var s in summaries) Console.WriteLine($"  {s}");

                // ── Scenario 4: Price Label ───────────────────────────────────
                Console.WriteLine("\n--- Scenario 4: Price Label ---");
                var labels = TransformProducts(products,
                    p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");
                foreach (var l in labels) Console.WriteLine($"  {l}");

                // ── Scenario 5: Low-Stock Alert ───────────────────────────────
                Console.WriteLine("\n--- Scenario 5: Low-Stock Alert ---");
                var lowStock = FilterProducts(products, p => p.Stock < 20);
                foreach (var p in lowStock)
                    Console.WriteLine($"  [LOW STOCK] {p.Name}: only {p.Stock} left!");

                Console.WriteLine();
            }
            #endregion
        }
    }
}

