using System;
using System.Data;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.Arm;
using System.Transactions;
System.Console.WriteLine("Welcome to the Calculator V2");
System.Console.WriteLine("Now the calculator supports every operation with every number");

System.Console.WriteLine("Enter first number:");
string num1 = Console.ReadLine();

System.Console.WriteLine("Enter first operator (+, -, *, /, ^):");
string op1 = Console.ReadLine();

System.Console.WriteLine("Enter second number:");
string num2 = Console.ReadLine();

System.Console.WriteLine("Enter second operator (+, -, *, /, ^):");
string op2 = Console.ReadLine();

System.Console.WriteLine("Enter third number:");
string num3 = Console.ReadLine();

System.Console.WriteLine("Calculating the result...");
await Task.Delay(2000);

string expression = $"{num1} {op1} {num2} {op2} {num3}";
var result = new DataTable().Compute(expression, null);
System.Console.WriteLine($"The result of {expression} is: {result}");


