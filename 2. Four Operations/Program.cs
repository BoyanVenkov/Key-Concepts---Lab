using System.Collections.Generic;

double input1 = double.Parse(Console.ReadLine());
double input2 = double.Parse(Console.ReadLine());

//"{first number} + {second number} = {addition result}"

//"{first number} - {second number} = {subtraction result}"

// "{first number} * {second number} = {multiplication result}"

//"{first number} / {second number} = {division result}"

Console.WriteLine($"{input1:f2} + {input2:f2} = {input1 + input2:f2}");

Console.WriteLine($"{input1:f2} - {input2:f2} = {input1 - input2:f2}");

Console.WriteLine($"{input1:f2} * {input2:f2} = {input1 * input2:f2}");

Console.WriteLine($"{input1:f2} / {input2:f2} = {input1 / input2:f2}");
    