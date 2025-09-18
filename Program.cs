/* Using switch statements
Created on September 18, 2025
Created by Finn Gilbert
Asks the user to choose a language and then greet them in their own language.
*/
//Show the days of the week and their corresponding number
Console.WriteLine("Enter the number");
Console.WriteLine("1) Monday");
Console.WriteLine("2) Tuesday");
Console.WriteLine("3) Wednesday");
Console.WriteLine("4) Thursday");
Console.WriteLine("5) Friday");
Console.WriteLine("6) Saturday");
Console.WriteLine("7) Sunday");
Console.WriteLine("");
Console.Write(">> ");
string DayOfWeek = Console.ReadLine();

//Tell the user to say what day it is with the number using switch
switch (DayOfWeek)
{
    case "1":
        Console.WriteLine("Aack! I hate Mondays!");
        break;
    case "2":
        Console.WriteLine("It's Tuesday!");
        break;
    case "3":
        Console.WriteLine("Hump Daaaay!");
        break;
    case "4":
        Console.WriteLine("It's Thursday!");
        break;
    case "5":
        Console.WriteLine("TGIF!");
         break;
    case "6":
        Console.WriteLine("It's the weekend!");
        break;
    case "7":
        Console.WriteLine("It's the weekend!");
        break;
    default:
        Console.WriteLine("You did not enter a valid input!");
        break;
}
