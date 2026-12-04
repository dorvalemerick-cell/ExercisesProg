namespace CleanPolutedCity
{
   internal class Program
   {
      #region Methods
      public static string CleanPollutedCity(int pollutionLevel, int cleaningAttempts)
      {
         bool cleaned = false;

         for (int i = 0; i < cleaningAttempts; i++)
         {
            if (pollutionLevel <= 0)
               break;

            if (IsDivisibleByThree(pollutionLevel))
               continue;

            pollutionLevel -= (pollutionLevel % 5) + 1;
         }

         if (pollutionLevel < 0)
         {
            pollutionLevel = 0;
            cleaned = true;
         }

         string isCleaned = "";
         if (cleaned)
            isCleaned = "true";
         else
            isCleaned = "false";



         return $"Cleaned: {isCleaned}, Pollution: {pollutionLevel}";
      }

      /* ###################################### HELPER METHODS ###################################### */
      public static bool IsDivisibleByThree(int number)
      {
         if (number % 3 == 0)
            return true;
         return false;
      }
      #endregion

      /* ###################################### MAIN ###################################### */
      public static void Main(string[] args)
      {
         int pollutionLevel = 1000;
         int cleaningAttempts = 100;

         string result = CleanPollutedCity(pollutionLevel, cleaningAttempts);
         Console.WriteLine(result);
      }
   }
}
