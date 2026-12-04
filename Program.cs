using AddisEats.Catalog;

Console.WriteLine("=== Exercise 1: Delivery fee ===");
Console.WriteLine(DeliveryFees.DeliveryFee("Bole")); // positional, default VIP false
Console.WriteLine(DeliveryFees.DeliveryFee(area: "Kazanchis", isVip: true)); // named arguments
Console.WriteLine(DeliveryFees.DeliveryFee("Piazza", isVip: false)); // positional + named, default shown below
Console.WriteLine(DeliveryFees.DeliveryFee("Bole", true)); // positional VIP call

Console.WriteLine("\n=== Exercise 2: Describe overloads ===");
var descriptions = new Describer();
descriptions.Describe(42);
descriptions.Describe("Addis Eats");
descriptions.Describe(125.50m);
Console.WriteLine("A fourth Describe(int) differing only by return type is not legal C#.");
Console.WriteLine("Uncomment the invalid example in the README to see compiler error CS0111.");

Console.WriteLine("\n=== Exercise 3: Restaurant ===");
var restaurant = new Restaurant
{
    Id = 101,
    Name = "Addis Kitchen",
    Area = "Bole"
};
Console.WriteLine($"Id: {restaurant.Id}");
Console.WriteLine($"Display name: {restaurant.DisplayName}");
restaurant.Name = "Addis Kitchen & Cafe";
Console.WriteLine($"Updated display name: {restaurant.DisplayName}");
// restaurant.Id = 202; // Does not compile: init-only property can only be set during initialization.

Console.WriteLine("\n=== Exercise 4: Record vs class equality ===");
var customerA = new Customer("Hana", "0911000000");
var customerB = new Customer("Hana", "0911000000");
Console.WriteLine($"Record instances equal: {customerA == customerB}");

var classCustomerA = new CustomerClass("Hana", "0911000000");
var classCustomerB = new CustomerClass("Hana", "0911000000");
Console.WriteLine($"Class instances equal: {classCustomerA == classCustomerB}");
Console.WriteLine("Records compare their data by value; ordinary classes use reference equality by default.");

Console.WriteLine("\n=== Exercise 5: LINQ chains ===");
List<Order> orders = CreateSampleOrders();

var boleOver500 = orders
    .Where(order => order.Area == "Bole" && order.Amount > 500m)
    .ToList();
Console.WriteLine($"Bole orders over 500 ETB: {boleOver500.Count}");

var customerNames = orders
    .Select(order => order.CustomerName)
    .OrderBy(name => name)
    .ToList();
Console.WriteLine("Customer names: " + string.Join(", ", customerNames));

decimal kazanchisRevenue = orders
    .Where(order => order.Area == "Kazanchis")
    .Sum(order => order.Amount);
Console.WriteLine($"Kazanchis revenue: {kazanchisRevenue:N2} ETB");

const int pageSize = 10;
const int pageNumber = 3;
var pageThree = orders
    .OrderByDescending(order => order.OrderedAt)
    .Skip((pageNumber - 1) * pageSize)
    .Take(pageSize)
    .ToList();
Console.WriteLine($"Page {pageNumber} (newest first):");
foreach (var order in pageThree)
{
    Console.WriteLine($"Order {order.Id}: {order.CustomerName}, {order.OrderedAt:yyyy-MM-dd}, {order.Amount:N2} ETB");
}

Console.WriteLine("\n=== Exercise 6: Interface-based discount policies ===");
decimal originalAmount = 1000m;
PrintDiscountedAmount(originalAmount, new TenPercentDiscount());
PrintDiscountedAmount(originalAmount, new FiftyBirrDiscount());
PrintDiscountedAmount(originalAmount, new FixedTwentyBirrDiscount());
Console.WriteLine("The same method accepts all three policies through IDiscountPolicy.");

Console.WriteLine("\n=== Exercise 7: ArgumentException and finally ===");
Console.WriteLine("Calling with a valid amount:");
TryValidateAmount(100m);
Console.WriteLine("Calling with an invalid amount:");
TryValidateAmount(0m);

static void PrintDiscountedAmount(decimal amount, IDiscountPolicy policy)
{
    Console.WriteLine($"{policy.GetType().Name}: {policy.Apply(amount):N2} ETB");
}

static void TryValidateAmount(decimal amount)
{
    try
    {
        AmountValidator.ValidatePositiveAmount(amount);
        Console.WriteLine($"Accepted amount: {amount:N2} ETB");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Caught exception: {ex.Message}");
    }
    finally
    {
        Console.WriteLine("Finally block executed.");
    }
}

static List<Order> CreateSampleOrders()
{
    var areas = new[] { "Bole", "Kazanchis", "Piazza" };
    var names = new[] { "Abebe", "Hana", "Dawit", "Sara", "Meron" };
    var result = new List<Order>();

    for (int i = 1; i <= 30; i++)
    {
        result.Add(new Order(
            i,
            names[(i - 1) % names.Length],
            areas[(i - 1) % areas.Length],
            250m + (i * 35m),
            new DateTime(2026, 11, 1).AddDays(i)));
    }

    return result;
}
