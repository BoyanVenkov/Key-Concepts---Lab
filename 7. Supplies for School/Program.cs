double pens = double.Parse(Console.ReadLine()) * 5.80;
double markers = double.Parse(Console.ReadLine()) * 7.20;
double boardCleaner = double.Parse(Console.ReadLine()) * 1.20;

double discount = double.Parse(Console.ReadLine());

double totalPrice = (pens + markers + boardCleaner) * ((100 - discount) / 100);

Console.WriteLine(totalPrice);