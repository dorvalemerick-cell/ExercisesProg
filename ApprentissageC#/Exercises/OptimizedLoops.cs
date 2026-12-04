namespace OptimizedLoops
{
   internal class Program
   {

      #region Methods

      ///<summary>
      /// Author: Emerick Dorval
      /// Descritption: return the number of times  a specified value shows up in a 2d jagged array using multiple loops
      /// Date: 3-12-2026
      /// </summary>
      public static int OptimizeSearchAlgorithm(int[][] data, int target)
      {
         // Normal loop
         int sumNormalLoop = 0;
         for (int i = 0; i < data.Length; i++)
         {
            for (int j = 0; j < data[i].Length; j++)
            {
               sumNormalLoop += IsEqualToTarget(data[i][j], target);
            }
         }

         // Optimized loop
         int rows = data.Length;
         int sumOptimizedLoop = 0;

         for (int i = 0; i < rows; i++)
         {
            int cols = data[i].Length;
            for (int j = 0; j < cols; j++)
            {
               sumOptimizedLoop += IsEqualToTarget(data[i][j], target);
            }
         }


         // foreach loop
         int sumForeach = 0;
         foreach (int[] row in data)
         {
            foreach (int col in row)
            {
               sumForeach += IsEqualToTarget(col, target);
            }
         }

         return sumOptimizedLoop;
      }
      public static int IsEqualToTarget(int number, int target)
      {
         int sum = 0;
         if (number == target)
            sum++;
         else
            return 0;
         return sum;
      }
      #endregion


      public static void Main(string[] args)
      {
         int[][] matrix = new int[][] {
            new int[] { 1, 4, 2 },
            new int[] { 9, 2, 7, 3, 6, 2 },
            new int[] { 8, 5, 2,  }
         };
         int target = 2;

         int resultOptimizedSearch = OptimizeSearchAlgorithm(matrix, target);
         Console.WriteLine(resultOptimizedSearch);
      }
   }
}
