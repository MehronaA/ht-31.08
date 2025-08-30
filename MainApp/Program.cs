using Infrastructure.Services;

// Console.WriteLine("1.Get all");
// Console.WriteLine("2.Create");
// Console.WriteLine("3.Update");
// Console.WriteLine("4.Delete");
// Console.Write("Choose your option: ");
// var a = Convert.ToInt32(Console.ReadLine());
// var userService = new UserService();
// var productService = new ProductService();
// var marketService = new MarketService();
// var categoryService = new CategoryService();
// if (a == 1)
// {
//     Console.WriteLine("What table you want to get");
//     Console.WriteLine("1.Users");
//     Console.WriteLine("2.Markets");
//     Console.WriteLine("3.Categories");
//     Console.WriteLine("4.Products");
//     var b = Convert.ToInt32(Console.ReadLine());
//     if (b == 1)
//     {
//         var users = userService.GetUsers();
//         Console.WriteLine("ID\tFullName\tEmail\tPhone");
//         foreach (var user in users)
//         {
//             Console.WriteLine($"{user.Id}\t{user.FullName}\t{user.Email}\t{user.Phone}");
//         }
//     }
//     if (b == 2)
//     {
//         var markets = marketService.GetMarkets();
//         Console.WriteLine("ID\tName\tAddress");
//         foreach (var market in markets)
//         {
//             Console.WriteLine($"{market.Id}\t{market.Name}\t{market.Address}");
//         }
//     }
//     if (b == 3)
//     {
//         var categories = categoryService.GetCategories();
//         Console.WriteLine("ID\tName");
//         foreach (var category in categories)
//         {
//             Console.WriteLine($"{category.Id}\t{category.Name}");
//         }
//     }
//     if (b == 4)
//     {
//         var products= productService.GetProducts();
//         Console.WriteLine("ID\tName");
//         foreach (var product in products)
//         {
//             Console.WriteLine("Id\tName\tPrice");
//             Console.WriteLine($"{product.Id}\t{product.Name},{product.Price},{product.CategoryId},{product.MarketId},{product.Quantity}");
//         }

//     }

// }
var userService = new UserService();
var productService = new ProductService();
var marketService = new MarketService();
var categoryService = new CategoryService();
