using System;
using System.Linq;
class MyClass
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
        // Console.WriteLine("Введіть число №1: ");
        // int FirstDijital = int.Parse(Console.ReadLine());
        // Console.WriteLine("Введіть число №2: ");
        // int SecondDijital = int.Parse(Console.ReadLine());
        // Console.WriteLine("Введіть число №3: ");
        // int ThirdDijital = int.Parse(Console.ReadLine());
        // for (int i = 0; i > count; i++)
        // {
        //     if (FirstDijital > SecondDijital && SecondDijital > ThirdDijital)
        //     {
        //         count++;
        //         Console.WriteLine(count);
        //     }
        //     
        // }
       
       //Task 7.
       
       // for (int i = 1; i <= 30; i++)
       // {
       //    Console.WriteLine(i);
       //     
       //     if ( i % 3 == 0 && i % 5 == 0 )
       //     {
       //         i++;
       //      Console.WriteLine("FizzBuzz");
       //     }
       //     else if (i % 5 == 0)
       //     {
       //         i++;
       //         Console.WriteLine("Buzz");
       //     }
       //     else if (i % 3 == 0)
       //     {
       //         i++;
       //         Console.WriteLine("Fizz");
       //     }
       //     
       //     
       // }
       
       //Task 8.
       //
       // int[] a = { 5, 12, 3, 9, 21, 7 };
       // int max = a[0];
       // int summa = 0;
       // for (int i = 0; i < a.Length; i++)
       // {
       //     summa += max;
       //     if (a[i] > max)
       //     {
       //         
       //         Console.WriteLine(max);
       //     }
       //
       //
       // }
       // summa /= 6;
       // Console.WriteLine("Середнє арифметичне: " + summa);
       
       //Task 9.
       
       // Console.WriteLine("Введіть слово: ");
       // string word = Console.ReadLine();
       // string Reverse = Strings.StrReverse(word);
       // Console.WriteLine(Reverse);
       // if (word == Reverse)
       // {
       //     Console.WriteLine("Паліндром");
       // }
       // else 
       // {
       //     Console.WriteLine("Не паліндром");
       // }
       //
       //Task 10.
      
       
       //static void IsPrime(int n)
      // {
           // int i = 1;
           //
           //     Console.WriteLine(i);
           //     if (i % i >= 1 && i % 1 != 0)
           //     {
           //         i++;
           //         Console.WriteLine("Просте число");
           //     }
           //     else if (i % i == 0 )
           //     {
           //         i++;
           //         Console.WriteLine("Непросте");
           //     }
           
           // int[] numbers = { 1, 3, 5, 4, 7, 8, 9, 2 };
           // Array.Sort(numbers);
           // foreach (int i in numbers)
           // {
           //     if (i >= 4 && i != 5)
           //     {
           //         Console.WriteLine(i);
           //     }
           //     
           //     
           // }
           
           //1
           int[] numbers = { 4, 9, 2, 9, 7 };
           
           
               int MaxIndex(int[] arr, int number)
               {
                   for (int i = 0; i < numbers.Length; i++)
                   {
                       if (number == numbers[i])
                       {
                           return i;
                       }
                       
                   }
                  
           
           
                   return 0;
               }
               Console.WriteLine(MaxIndex(numbers,9));
           
           //2
           // int[] test1 = { 5, 3, 8, 3 };
           //
           // int FindIndex(int[] arr, int value)
           // {
           //     for (int i = 0; i < test1.Length; i++)
           //     {
           //         if (value == arr[i])
           //         {
           //             return i;
           //         } 
           //     }
           //
           //     return -1;
           // }
           // Console.WriteLine(FindIndex(test1, 11));





           //3

           // int[] test1 = { 1, 2, 2, 5, 9 }; //true
           // int[] test2 = { 1, 4, 3 }; //false
           //
           // bool IsSorted(int[] arr)
           // {
           //     for (int i = 0; i < test1.Length; i++)
           //     {
           //         int a = test1[0];
           //         if ( i > a )
           //         {
           //             return true;
           //         }   
           //         // if ( i < test2[0] )
           //         // {
           //         //     return false;
           //         // }
           //     }
           //
           //     return false;
           // }

           //6
           // int[] test1 = { 4, 1, 4, 2, 7, 1, 4 };
           // int[] test2 = { 1, 2, 3 };
           //
           // void PrintDuplicates(int[] arr)
           // {
           //     foreach (int a in test1)
           //     {
           //         if (a == test1[0])
           //         {
           //             Console.WriteLine(test1[0]);
           //             
           //         }
           //         else if (a == test1[1])
           //         {
           //             Console.WriteLine(test1[1]);
           //         }
           //         
           //     }
           // }
           // PrintDuplicates(test1);

           //Homework 1.
           // for (int i = 10; i <= 20; i += 3)
           // {
           //     Console.WriteLine(i);
           // }
           //Homework 2.
           // for (int i = 10; i <= 20; i += 1)
           // {
           //     Console.WriteLine(i);
           // }
           //Homework 3.
           // for (int i = 10; i >= 5; i--)
           // {
           //     Console.WriteLine(i);
           // }
           //Homework 4.
           // for (int i = 0; i <= 100; i += 10)
           // {
           //     Console.WriteLine(i);
           // }




    }

    
     
           //    public class Student
           // {
           //     string Name = "Den";
           //     int Grade = 10;
           //     static void PrintInfo()
           //     {
           //         List<string> Students = new List<string>() { "Den", "Nik", "John" };
           //         Student myObj = new Student();
           //         Console.WriteLine(myObj.Name);
           //     }
           //     
           // }
        
    
           
    }




    
        
        
        
        
     
          





    

    


 