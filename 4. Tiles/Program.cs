double bathroomWidth = double.Parse(Console.ReadLine());
double bathroomHeight = double.Parse(Console.ReadLine());

double tileWidth = double.Parse(Console.ReadLine());
double tileHeight = double.Parse(Console.ReadLine());

double tileArea = tileWidth * tileHeight;

double bathroomArea = bathroomWidth * bathroomHeight * 1.1;

double tileNeeded = Math.Round(bathroomArea /  tileArea);

Console.WriteLine(tileNeeded);