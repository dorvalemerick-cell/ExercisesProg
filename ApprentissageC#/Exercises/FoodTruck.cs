namespace FoodTruck
{
   internal class Program
   {
      public static void Main(string[] args)
      {
         string[] foodTrucks = { "Mexican", "Italian", "Chinese", "Japanese", "Indian", "Thai", "Greek", "French" };

         int rows = 4;
         int cols = 4;

         string foodTruckFestival = CreateFoodTruckFestival(rows, cols, foodTrucks);
         Console.WriteLine(foodTruckFestival);
      }

      public static string CreateFoodTruckFestival(int rows, int cols, string[] foodTrucks)
      {
         List<char> letters = new List<char>()!;

         foreach (string elements in foodTrucks)
         {
            letters.Add(elements[0]);
         }

         string grid = "";
         int index = 0;

         for (int i = 0; i < rows; i++)
         {
            for (int j = 0; j < cols; j++)
            {
               if (index < letters.Count)
               {
                  grid += $"[{letters[index]}]";
                  index++;
               }
               else
                  grid += "[ ]";
            }
            grid += "\n";
         }
         return grid;
      }
   }
}
