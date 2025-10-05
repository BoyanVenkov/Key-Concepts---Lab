double tPrice = double.Parse(Console.ReadLine());
double tQuantity = double.Parse(Console.ReadLine());

double cPrice = double.Parse(Console.ReadLine());
double cQuantity = double.Parse(Console.ReadLine());

double tomatoPrice = tPrice * tQuantity;
double cucumberPrice  = cPrice * cQuantity;

double totalPrice = tomatoPrice + cucumberPrice;
Console.WriteLine($"{totalPrice:f2}");