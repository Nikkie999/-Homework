using System;
using Microsoft.VisualBasic;

class Program
{
    static void Main()
    {
        //Task 1.
        // Console.WriteLine("Hello, C#!");
        // //Task 2.
        // string Name = "Мене звати Нік";
        // int MyAge = 19;
        // double MyHeight = 1.86;
        // Console.WriteLine($"{Name}, мені {MyAge} років, мій зріст {MyHeight}");
        //Task 3.
        // Console.WriteLine("Введіть перше число: ");
        // int FirstDigital = int.Parse(Console.ReadLine());
        // Console.WriteLine("Введіть друге число: ");
        // int SecondDigital = int.Parse(Console.ReadLine());
        // Console.WriteLine(FirstDigital + SecondDigital);
        // Console.WriteLine(FirstDigital - SecondDigital);
        // Console.WriteLine(FirstDigital * SecondDigital);
        // Console.WriteLine(FirstDigital / SecondDigital);
        // Console.WriteLine(FirstDigital % SecondDigital);
        //Task 4.
        
            // Console.WriteLine("Введіть число: ");
            // int Number = int.Parse(Console.ReadLine());
            //
            // if (Number % 2 == 0 )
            // {
            //     Console.WriteLine("Парне");
            // }
            // else 
            // {
            //     Console.WriteLine("Непарне");
            // }
        
        
         
        //Task 5.
        // int count = 0;
        // for (int i = 0; i > count; i++)
        // {
        //     
        //     Console.WriteLine("Введіть число №1: ");
        //     int FirstDijital = int.Parse(Console.ReadLine());
        //     Console.WriteLine("Введіть число №2: ");
        //     int SecondDijital = int.Parse(Console.ReadLine());
        //     Console.WriteLine("Введіть число №3: ");
        //     int ThirdDijital = int.Parse(Console.ReadLine());
        //     
        //     
        //     Console.WriteLine(count);
        //     
        // }
       
       //Task 7.
      // int count = 0;
       
       //for (int i = 1; i <= 30; i++)
       {
         //  Console.WriteLine(i);
           
           // if ( i / 3 == count )
           // {
           //     count++;
           //  Console.WriteLine("Fizz");
           // }
           // else if (i / 5 == count)
           // {
           //     count++;
           //     Console.WriteLine("Buzz");
           // }
           // else if (i / 3 == count && i / 5 == count)
           // {
           //     count++;
           //     Console.WriteLine("FizzBuzz");
           // }
           
           
       }
       
       //Task 8.

       // int[] a = { 5, 12, 3, 9, 21, 7 };
       // int Max = a.Max();
       // int Min = a.Min();
       // Console.WriteLine("Максимум: " + Max);
       // Console.WriteLine("Мінімум: " + Min);
       // double summa = 0;
       // for (int i = 0; i < a.Length; i++)
       // { 
       //     summa += a[i];
       //     
       // }
       // summa /= 6;
       // Console.WriteLine("Середнє арифметичне: " + summa);
       
       //Task 9.
       
       Console.WriteLine("Введіть слово: ");
       string word = Console.ReadLine();
       string Reverse = Strings.StrReverse(word);
       Console.WriteLine(Reverse);
       if (word == Reverse)
       {
           Console.WriteLine("Паліндром");
       }
       else
       {
           Console.WriteLine("Не паліндром");
       }
       
       //Task 10.
       // static bool IsPrime(int n)
       // {
       //     
       // }





    }
}
    


 