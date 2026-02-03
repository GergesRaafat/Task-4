using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* Q1 */

            //Method 1  
            //int[] classs;
            //classs = new int[3];
            //classs[0] = 1;
            //classs[1] = 2;
            //classs[2] = 3;

            //Method 2
            //int[] classs2 = new int[] { 1, 2, 3 };

            //Method 3
            //int[] classs3 = { 1, 2, 3 };
            //defult values of array in int = 0 , string = null , bool = false

            /* Q2 */
            //int[] arr1 = {1,2,3, };
            //int[] arr2 = arr1;
            //arr2[0] = 10;
            //Console.WriteLine(arr1[0]); // Output: 10
            //Console.WriteLine(arr2[0]); // Output: 10

            //int[] arr1 = { 1, 2, 3, };
            //int[] arr2 = (int[])arr1.Clone();
            //arr2[0] = 10;
            //Console.WriteLine(arr1[0]); // Output: 1
            //Console.WriteLine(arr2[0]); // Output: 10
            //Array.Clone() creates a new array with copied elements, while Array.Copy() copies elements into an existing array with more control over the copy process.

            /* Q3 */
            //int[,] Grades = new int[3, 3];
            //for (int i = 0; i < Grades.GetLength(0); i++)
            //{
            //    Console.WriteLine($"student {i+1}");
            //    for (int j = 0; j < Grades.GetLength(1); j++)
            //    {
            //        Console.Write($"Enter grade for student {i + 1}, subject {j + 1}: ");
            //       bool flag = int.TryParse(Console.ReadLine(), out Grades[i, j]);
            //        if (!flag)
            //        {
            //            Console.WriteLine("Invalid input. Please enter an integer value.");
            //            j--; // Decrement j to repeat the input for the same subject
            //        }
            //    }
            //}
            //Length returns the total number of elements in a multidimensional array, while GetLength(dimension) returns the size of a specific dimension such as rows or columns.

            /* Q4 */
            int[] numbers = { 5, 3, 8, 1, 2 };
            //    Array.Sort(numbers);
            //    Change: Elements reordered from smallest to largest.

            //    array.Reverse(numbers);
            //Change: First element becomes last, last becomes first.

            //    int index = Array.IndexOf(numbers, 3);
            //Console.WriteLine(index);

            //    Array.Clear(numbers, 0, numbers.Length);
            //Change: All values cleared(not removed, just reset).

            //foreach (int num in numbers)
            //{
            //    Console.WriteLine(num);
            //}

            /* Q5 */
            int[] arraynum = { 1, 2, 3, 4, 5 };
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine(arraynum[i]);
            //}

            //foreach( int num in arraynum)
            //    {
            //        Console.WriteLine(num);

            //    }

            //int end = arraynum.Length -1 ;
            //    Console.WriteLine(end);

            //while (end >= 0)
            //{
            //    Console.WriteLine(arraynum[end]);
            //    end--;
            //}
            // Because foreach is designed for safe iteration without modification.

            /* Q6 */
            //    int num;
            //    bool valid;
            //    do
            //    {
            //        Console.Write("Enter a positive odd number: ");
            //        string input = Console.ReadLine();
            //        valid = int.TryParse(input, out num) && num > 0 && num % 2 != 0;
            //        if (!valid)
            //        {
            //            Console.WriteLine("Invalid input. Please enter a POSITIVE ODD number.\n");
            //        }

            //    } while (!valid);
            //    Console.WriteLine($"You entered a valid positive odd number: {num}");

            //}
            //Input validation is important because users are unpredictable — and your program must stay safe, correct, and stable no matter what they type.

            /*Q7 */
            int[,] index = { { 2, 3,8 }, { 2, 5,5 } };

            for (int i = 0; i < index.GetLength(0); i++) 
            {
                for (int j = 0; j < index.GetLength(1); j++)
                {
                    Console.WriteLine(index[i, j]);
                }
                Console.WriteLine();
            }
            //Formatting a 2D array for readability involves printing each row on a new line, aligning columns using spacing or tabs, and optionally adding labels or separators.

            /*Q8*/
            //Console.WriteLine("enter month number");
            //string input = Console.ReadLine();
            //int.TryParse(Console.ReadLine(), out int number);

            //    if (number == 1)
            //    {
            //        Console.WriteLine("january");
            //    }
            //    else if (number == 2)
            //    {
            //        Console.WriteLine("february");
            //    }
            //    else if (number == 3)
            //{
            //    Console.WriteLine("march");
            //}
            //else if (number == 4)
            //{
            //    Console.WriteLine("april");
            //}
            //else if (number == 5)
            //{
            //    Console.WriteLine("may");
            //}
            //else if (number == 6)
            //{
            //    Console.WriteLine("june");
            //}
            //else if (number == 7)
            //{
            //    Console.WriteLine("july");
            //}
            //else if (number == 8)
            //{
            //    Console.WriteLine("august");
            //}
            //else if (number == 9)
            //{
            //    Console.WriteLine("september");
            //}
            //else if (number == 10)
            //{
            //    Console.WriteLine("october");
            //}
            //else if (number == 11)
            //{
            //    Console.WriteLine("november");
            //}
            //else if (number == 12)
            //{
            //    Console.WriteLine("december");
            //}
            //else
            //{
            //    Console.WriteLine("invalid month number");

            //};

            //switch (number)
            //{
            //    case 1: Console.WriteLine("junaury"); break;
            //    case 2: Console.WriteLine("february"); break;
            //    case 3: Console.WriteLine("march"); break;
            //    case 4: Console.WriteLine("Abril;"); break;
            //    case 5: Console.WriteLine("May"); break;
            //    case 6: Console.WriteLine("June"); break;
            //    case 7: Console.WriteLine("July"); break;
            //    case 8: Console.WriteLine("August"); break;
            //    case 9: Console.WriteLine("September"); break;
            //    case 10: Console.WriteLine("October"); break;
            //    case 11: Console.WriteLine("November"); break;
            //    case 12: Console.WriteLine("December"); break;
            //    default: Console.WriteLine("Invalid month number"); break;}
            //A switch statement is preferred when comparing a single variable against multiple fixed values because it improves readability and maintainability.

            /* Q9 */
            //int[] nums = {5,8,4,6,3,7 };
            //Array.Sort(nums);
            //foreach (int num in nums)
            //{
            //    Console.Write(num + " ");
            //}
            //int searchValue = 2;
            //int first = Array.IndexOf(nums, searchValue);
            //int last = Array.LastIndexOf(nums, searchValue);

            //Console.WriteLine($"\nSearchValue occurrence of {searchValue}");
            //Console.WriteLine($"\nFirst occurrence of {searchValue}: {first}");
            //Console.WriteLine($"Last occurrence of {searchValue}: {last}");
            //Array.Sort uses an introspective sort algorithm, giving it an O(n log n) time complexity in both average and worst cases.

            /*Q10*/
            //int[] arr = { 1, 2, 3, 4, 5 };
            //int ar=0;
            //for(int i = 0; i < arr.Length; i++)
            //{
            //    ar +=arr[i];
            //}
            //Console.WriteLine(ar);

            //foreach (int num in arr)
            //{
            //    ar += num;
            //}
            //Console.WriteLine(ar);
            //For arrays, for and foreach have the same performance because foreach is optimized by the compiler, so the choice should be based on readability and intent, not speed.

            /*Q12*/
            // Enum[] dayofweek = { DayOfWeek.Sunday, DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday };
            //Console.WriteLine("enter");
            //string input = Console.ReadLine();
            //int number;
            //     int.TryParse(Console.ReadLine(), out number);
            //DayOfWeek day = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), number.ToString());
            //Console.WriteLine(day);
            //If the number is outside 1–7, Enum.Parse will still work but produce an invalid enum value.That’s why we validated the input first.

            /* https://www.linkedin.com/in/gerges-raafat-aa80ab27a/ */





        }
    }
}
