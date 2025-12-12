//Task1
// int n = int.Parse(Console.ReadLine());
// Console.WriteLine("Even: " + EvenCount(n));
// Console.WriteLine("Odd:  " + OddCount(n));
// Console.WriteLine("Zero: " + ZeroCount(n));
// Console.WriteLine("Digits:" + DigitCount(n));
// Console.WriteLine("Min:   " + MinDigit(n));
// Console.WriteLine("Max:   " + MaxDigit(n));
// Console.WriteLine("Sum:   " + SumDigit(n));

// int EvenCount(int n)
// {
//     int Even = 0;
//     for (int i = n; i > 0; i /= 10)
//     {
//         int a = i % 10;
//         if (a % 2 == 0)
//         {
//             Even++;
//         }
//     }
//     return Even;
// }
// int OddCount(int n)
// {
//     int Odd = 0;
//     for (int i = n; i > 0; i /= 10)
//     {
//         int a = i % 10;
//         if (a % 2 != 0)
//         {
//             Odd++;
//         }
//     }
//     return Odd;
// }
// int ZeroCount(int n)
// {
//     int Zentro = 0;
//     for (int i = n; i > 0; i /= 10)
//     {
//         int a = i % 10;
//         if (a == 0)
//         {
//             Zentro++;
//         }
//     }
//     return Zentro;
// }
// int DigitCount(int n)

// {
//     int Digits = 0;
//     for (int i = n; i > 0; i /= 10)
//     {
//         int a = i % 10;
//         if (a < 10)
//         {
//             Digits++;
//         }
//     }
//     return Digits;
// }
// int MinDigit(int n)
// {
//     int min = 10;
//     for (int i = n; i > 0; i /= 10)
//     {
//         int a = i % 10;
//         if (a < min)
//         {
//             min = a;
//         }
//     }
//     return min;
// }
// int MaxDigit(int n)
// {
//     int max = -10;
//     for (int i = n; i > 0; i /= 10)
//     {
//         int a = i % 10;
//         if (a > max)
//         {
//             max = a;
//         }
//     }
//     return max;
// }
//int SumDigit(int n)
// {
//     int a=0;
//     for (int i = n; i > 0; i /= 10)
//     {
//         a += i % 10;
//     }
//     return a;
// }

//Task2
// int n = int.Parse(Console.ReadLine());
// Console.WriteLine(CheckGrade(n));
// char CheckGrade(int grade)
// {
//     char a;
//     if (grade >=90 && grade <= 100)
//     {
//         a = 'A';
//     }
//     else if (grade >=80 && grade <=89)
//     {
//         a = 'B';
//     }
//     else if (grade >=70 && grade <=79)
//     {
//         a = 'C';
//     }
//     else if (grade >= 60 && grade <= 69)
//     {
//         a = 'D';
//     }
//     else
//     {
//         a = 'F';
//     }
//     return a;
// }

//Task3
int n = int.Parse(Console.ReadLine());
int[] arr = new int[n];
for(int i = 0; i <n; i++)
{
    arr[i] = int.Parse(Console.ReadLine());
}
 Console.WriteLine("Even: " + EvenCount(n));
 Console.WriteLine("Odd: " + OddCount(n));
 Console.WriteLine("Zero: " + ZeroCount(n));
 Console.WriteLine("Digits: " + DigitCount(n));
 Console.WriteLine("Min: " + MinDigit(n));
 Console.WriteLine("Max: " + MaxDigit(n));
 Console.WriteLine("Sum: " + SumDigit(n));
 int EvenCount(int n)
 {
     int Even = 0;
     for (int i = n; i > 0; i /= 10)
     {
         int a = i % 10;
         if (a % 2 == 0)
         {
             Even++;
         }
     }
     return Even;
 }
 int OddCount(int n)
 {
     int Odd = 0;
     for (int i = n; i > 0; i /= 10)
     {
         int a = i % 10;
         if (a % 2 != 0)
         {
             Odd++;
         }
     }
     return Odd;
 }
 int ZeroCount(int n)
 {
     int Zentro = 0;
     for (int i = n; i > 0; i /= 10)
     {
         int a = i % 10;
         if (a == 0)
         {
             Zentro++;
         }
     }
     return Zentro;
 }
 int DigitCount(int n)
 {
     int Digits = 0;
     for (int i = n; i > 0; i /= 10)
     {
         int a = i % 10;
         if (a < 10)
         {
             Digits++;
         }
     }
     return Digits;
 }
 int MinDigit(int n)
 {
     int min = 10;
     for (int i = n; i > 0; i /= 10)
     {
         int a = i % 10;
         if (a < min)
         {
             min = a;
         }
     }
     return min;
 }
 int MaxDigit(int n)
 {
     int max = -10;
     for (int i = n; i > 0; i /= 10)
     {
         int a = i % 10;
         if (a > max)
         {
             max = a;
         }
     }
     return max;
 }
int SumDigit(int n)
 {
     int a=0;
     for (int i = n; i > 0; i /= 10)
     {
         a += i % 10;
     }
     return a;
 }