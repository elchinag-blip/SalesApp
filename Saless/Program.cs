using Sales.Data;

ProductContext context = new();


while (true)
{
    Console.WriteLine("Choose an option:");
    Console.WriteLine("1. View all products");
    Console.WriteLine("2. Search product by name");
    Console.WriteLine("3. Get product by ID");
    Console.WriteLine("4. Sort products by price");
    Console.WriteLine("5. Get total price of all products");
    Console.WriteLine("6. Show count of products");
    Console.WriteLine("7. Exit");

    string? choice = Console.ReadLine();

    if (choice != null)

        switch (choice)
        {
            case "1":
                context.GetAllProductData();
                break;
            case "2":
                Console.WriteLine("Enter product name:");
                string? name = Console.ReadLine();
                context.SearchProductByName(name);
                break;
            case "3":
                Console.WriteLine("Enter product ID:");
                int id = int.Parse(Console.ReadLine()!);
                context.GetProductById(id);
                break;
            case "4":
                context.SortProductsByPrice();
                break;
            case "5":
                context.GetTotalPriceOfAllProducts();
                break;
            case "6":
                context.ShowCountOfProducts();
                break;
            case "7":
                return;
            default:
                Console.WriteLine("Invalid choice. Please try again.");
                break;
        }

}



//Console.WriteLine("Do you want ti all product? Write just all product");
//string? allproduct = Console.ReadLine();

//context.GetAllProductData();


//Console.WriteLine("Do you want to search product by name? Write product name");
//string? name = Console.ReadLine();

//context.SearchProductByName(name);

//Console.WriteLine("Do you want to get product by id? Write product id");
//int id = int.Parse(Console.ReadLine()!);
//context.GetProductById(id);


//Console.WriteLine("Sort product for price write sort");
//string? sortPrice = Console.ReadLine();
//context.SortProductsByPrice();

//Console.WriteLine("Do you want to look at all product total price? write total price");
//string? totalPrice = Console.ReadLine();
//context.GetTotalPriceOfAllProducts();

//Console.WriteLine("If you want to looking count of product then write count");
//string? count = Console.ReadLine();
//context.ShowCountOfProducts();

