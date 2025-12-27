using Sales.Model;

namespace Sales.Data
{
    internal class ProductContext
    {
        public Product[] products;

        public ProductContext()
        {
            products = new Product[]
            {
                new Product(1, "Phone", "A smart device for daily communication and internet use", 500m),
                new Product(2, "Laptop", "A portable computer for work and study", 2500m),
                new Product(3, "Powerbank", "A portable battery to power devices on the go", 80m ),
                new Product(4, "Headphones", "For listening to music and making calls", 50m),
                new Product(5, "Tablet", "A device for media consumption and productivity", 200m),
                new Product(6, "Camera", "For taking photos and recording videos",150m ),
                new Product(7, "Smart Watch", "A wearable device to track health and notifications", 100m),
                new Product(8,"Smart Tv", "Internet-connected television for streaming", 2550m),
                new Product(9, "Speaker", "A portable device to play music", 250m)
            };
        }


        public void GetAllProductData()
        {
            foreach (var product in products)
            {
                Console.WriteLine($"Id :{product.Id}, Name: {product.Name}, Description: {product.Description}, Price :{product.Price}");
            }
        }

        public void SearchProductByName(string name)
        {

            bool faund = false;


            foreach (var product in products)
            {
                if (product.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Id :{product.Id}, Name: {product.Name}, Description: {product.Description}, Price :{product.Price}");

                    faund = true; break;
                }
            }

            if (!faund)
            {
                Console.WriteLine("Product not faund");
            }
        }

        public void GetProductById(int id)
        {
            bool faund = false;
            foreach (var product in products)
            {
                if (product.Id == id)
                {
                    Console.WriteLine($"Id :{product.Id}, Name: {product.Name}, Description: {product.Description}, Price :{product.Price}");
                    faund = true; break;
                }
            }
            if (!faund)
            {
                Console.WriteLine("Product not faund");
            }
        }


        public void SortProductsByPrice()
        {
            Array.Sort(products, (p1, p2) => p1.Price.CompareTo(p2.Price));
            GetAllProductData();
        }


        public void GetTotalPriceOfAllProducts()
        {
            decimal totalPrice = 0;
            foreach (var product in products)
            {
                totalPrice += product.Price;
            }
            Console.WriteLine($"Total price for all pruducts {totalPrice}");
        }

        public void ShowCountOfProducts()
        {
            Console.WriteLine($"Total count of products: {products.Length}");
        }
    }
}
