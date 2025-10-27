1. What happens when you divide an int variable by 0?
- It will receive DivideByZeroException error.

2. What happens when you divide a double variable by 0?
Return infinity.

3. What happens when you overflow an int variable, that is, set it to a value beyond its
range?
- It will throw OverflowException.

4. What is the difference between x = y++; and x = ++y;?
- x = y++ --> asign value y to x then increment y
- x = ++y --> increment y and then assign that value to x

5. What is the difference between break, continue, and return when used inside a loop
statement?
- break: exit the loop entirely
- continue: skip the rest of the iteration
- return: exit the method

6. What are the three parts of a for statement and which of them are required?
- intializer: execute once it start
- condition: evaluate before each iteration
- interator: increment/decrement

7. What is the difference between the = and == operators?
- =: assign variable
- ==: comparision

8. Does the following statement compile? for ( ; true; ) ;
- compile into infinite loop

9. What does the underscore _ represent in a switch expression?
- default case, named variables

10. What interface must an object implement to be enumerated over by using the foreach
statement?
- IEnumerable<T>


11. What will happen if this code executes?

```csharp
int max = 500;
for (byte i = 0; i < max; i++)
{
WriteLine(i);
}
```
Continue looping until 255 and then re-write 0 - 255 which repeat endlessly.
Can add if i > 255 then break, Console.writeLine("Maximum memory exceed for this data type!")
