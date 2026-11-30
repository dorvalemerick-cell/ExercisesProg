namespace MultipleConditions
{
   internal class Program
   {
      public static void Main(string[] args)
      {
         EvaluateApplication();
      }


      /* ########################### MULTIPLE CONDITIONS ###########################*/
      public static void EvaluateApplication()
      {
         // "Accepted" if at least 18 years old and score above 70
         // "Accepted with merit" if above conditions and has prior experience
         // "Provisionally Accepted" if at least 18 years old and hasa score in between 50 and 70 inclusive
         // "Rejected" in all other cases

         int iAge = 18;
         int iScore = 71;
         bool bPriorExperience = true;

         if (iAge >= 18 && iScore > 70 && bPriorExperience)
            Console.WriteLine("Accepted with merit");
         else if (iAge >= 18 && iScore > 70)
            Console.WriteLine("Accepted");
         else if (iAge >= 18 && (iScore >= 50 && iScore <= 70))
            Console.WriteLine("Provisionally Accepted");
         else
            Console.WriteLine("Rejected");


      }
   }
}
