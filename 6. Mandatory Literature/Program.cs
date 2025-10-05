int numPages = int.Parse(Console.ReadLine());
int pagesHour = int.Parse(Console.ReadLine());
int daysNeeded  = int.Parse(Console.ReadLine());

int pagesPerDay = numPages / pagesHour;

int totalDays = pagesPerDay / daysNeeded;

Console.WriteLine(totalDays);