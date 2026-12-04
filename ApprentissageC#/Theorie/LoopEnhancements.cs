namespace LoopEnhancement
{
   /// <summary>
   /// Author: Emerick Dorval
   /// Description: Personnal cheatsheet encompassing loop enhancement
   /// Date: 3-12-2026
   /// <\summary>
   internal class Program
   {
      #region Constant Variables
      const int FIRST_POS = 0;
      const int SECOND_POS = 1;
      const int THIRD_POS = 2;
      const int FOURTH_POS = 3;
      #endregion

      #region Global Variables
      #endregion

      #region Methods

      /* ######################################## SUM OF ALL ELELEMTS ######################################## */
      /// <summary>
      /// Author: Emerick Dorval
      /// Description: * Caluclate sum of all elements *
      /// Date: 3-12-2026
      /// </summary>
      public static int OptimizedSum(int[] numbers)
      {
         // Unoptimized Version
         int unoptimizedSum = 0;
         for (int i = 0; i < numbers.Length; i++)
         {
            unoptimizedSum += numbers[i];
         }

         // Optimized Version
         int arrayLength = numbers.Length;
         int optimizedSum = 0;

         for (int i = 0; i < arrayLength; i++)
         {
            optimizedSum += numbers[i];
         }
         return optimizedSum;
      }

      /* ######################################## COUNT TOTAL ELEMENTS IN AN ARRAY ######################################## */
      ///<summary>
      ///  Author: Emerick Dorval
      ///  Description: Count total number of elements in a jagged array
      ///  Date: 3-12-2026
      /// </summary>
      public static int CountElements(string[][] nestedArray)
      {
         int sumElements = 0;
         int rows = nestedArray.Length;

         for (int i = 0; i < rows; i++)
         {
            sumElements += nestedArray[i].Length;
         }

         return sumElements;

      }

      /* ######################################## FIND THE POSITION OF A SPECIFIED VALUE IN AN ARRAY (4 LOOPS) ######################################## */
      /// <sumamry>
      /// Author: Emerick Dorval
      /// Description: Find a target value with 4 different loops (for, foreach, while, do-while)
      /// Date: 3-12-2026
      /// </summary>
      public static int FindWithDifferentLoops(int[] numbers, int target)
      {
         int arrayLength = numbers.Length;
         int counter = 0;

         // Using do-while
         do
         {
            if (numbers[counter] == target)
            {
               return counter;
            }
            else
               counter++;
         } while (counter < arrayLength);


         // Using while loops
         while (counter < arrayLength)
         {
            if (numbers[counter] == target)
            {
               return counter;
            }
            counter++;
         }

         // Using foreach
         foreach (int element in numbers)
         {
            if (element == target)
            {
               return counter;
            }
            counter++;
         }

         // Using for loop
         for (int i = 0; i < arrayLength; i++)
         {
            if (numbers[i] == target)
            {
               return i;
            }
         }

         return -1;

      }


      /* ######################################## NUMBER OF SPECIFIED ELEMENTS IN AN ARRAY (4 LOOPS) ######################################## */
      /// <summary>
      /// Author: Emerick Dorval
      /// Description: return the sum of ever occurnce of a specified element in an array
      /// Date: 3-12-2026
      /// </summary>
      public static int[] FindElementOccurence(int[] numbers, int target)
      {
         int[] occurences = new int[4];
         int arrayLength = numbers.Length;
         int counter = 0;

         // Using for loop
         int forSum = 0;
         for (int i = 0; i < arrayLength; i++)
         {
            if (numbers[i] == target)
            {
               forSum++;
            }
         }

         // Using while loop
         int whileSum = 0;
         while (counter < arrayLength)
         {
            if (numbers[counter] == target)
               whileSum++;
            counter++;
         }

         // Using do-while
         int doWhileSum = 0;
         counter = 0;
         do
         {
            if (numbers[counter] == target)
               doWhileSum++;
            counter++;
         } while (counter < arrayLength);

         // Using foreach
         int foreachSum = 0;
         foreach (int element in numbers)
         {
            if (element == target)
               foreachSum++;
         }

         occurences[FIRST_POS] = forSum;
         occurences[SECOND_POS] = whileSum;
         occurences[THIRD_POS] = doWhileSum;
         occurences[FOURTH_POS] = foreachSum;

         return occurences;
      }
      /* ######################################## MAKE LOOP LOGIC MORE READALBE ######################################## */
      public static int RefactorArrayFilter(int[] numbers)
      {
         int arrayLength = numbers.Length;
         int originalSum = 0;
         int refactoredSum = 0;

         // Original
         for (int i = 0; i < arrayLength; i++)
         {
            if (numbers[i] % 3 == 0)
            {
               originalSum++;
            }
         }

         // Refactored
         foreach (int element in numbers)
         {
            refactoredSum += IsDivisibleByThree(element);
         }

         return refactoredSum;
      }
      public static int IsDivisibleByThree(int number)
      {
         int divisibleNumbers = 0;
         if (number % 3 == 0)
            divisibleNumbers++;
         else
            return 0;

         return divisibleNumbers;
      }

      #endregion

      /* ######################################## MAIN ######################################## */
      public static void Main(string[] args)
      {
         int[] numbers = { 3, 4, 6, 7, 9, 21, 15};


         string[][] matrix = new string[][] {
            new string[] { "dog", "cat", "mouse" },
            new string[] { "elephant" },
            new string[] { "monkey", "gorilla" },
            new string[] { "" }
         };

         int target = 4;



         // calls
         int resultOptimizedSum = OptimizedSum(numbers);

         int resultCountElements = CountElements(matrix);

         int resultFindWithDifferentLoops = FindWithDifferentLoops(numbers, target);

         int[] resultFindOccurences = FindElementOccurence(numbers, target);

         int resutlRefactorArrayFilter = RefactorArrayFilter(numbers);

         Console.WriteLine(resutlRefactorArrayFilter);

      }
   }
}
