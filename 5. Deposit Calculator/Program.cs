//amount = deposited amount + term of deposit * (deposited amount * annual interest rate) / 12



double depositAmm = double.Parse(Console.ReadLine());
double depositTerm = double.Parse(Console.ReadLine());
double interest = double.Parse(Console.ReadLine());

double output = depositAmm + depositTerm * (depositAmm * (interest / 100)) / 12;

Console.WriteLine($"{output:f2}");