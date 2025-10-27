/*
1. Data type
A person’s telephone number: string
A person’s height: float
A person’s age: int
A person’s gender (Male, Female, Prefer Not To Answer): enum
A person’s salary: decimal
A book’s ISBN: string
A book’s price: float
A book’s shipping weight: float
A country’s population: long
The number of stars in the universe: long
The number of employees in each of the small or medium businesses in the
United Kingdom (up to about 50,000 employees per business): int

2.What are the difference between value type and reference type variables? What is
boxing and unboxing?
Value types store have a copy of the data in its memory  while reference types points to 
the data, not storing it. Since multiple reference type variable can point to the same object,
modifying in one will modify the others while value-type var will not affected.

3. What is meant by the terms managed resource and unmanaged resource in .NET
Managed Resources:
An object handled by the .NET runtime’s garbage collector (GC). Memory allocation and cleanup 
are automatic.

Unmanaged Resources:
An object outside the GC’s control. The .NET runtime cannot free it automatically like file 
handles, database connections, sockets,...

4. Whats the purpose of Garbage Collector in .NET?
The Garbage Collector automatically manages memory by identifying and freeing objects that are no 
longer in use, eliminating the need for manual memory management.

*/
using System;

namespace hackname
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hallo");

            Console.Write("Enter your favorite food");
            String? food = Console.ReadLine();

            Console.Write("Enter your age");
            String? age = Console.ReadLine();

            Console.Write("Enter your street address number: ");
            string? addressNumber = Console.ReadLine();

            Console.WriteLine("Your hacker name is " + food + age + addressNumber);
        }
    }
}