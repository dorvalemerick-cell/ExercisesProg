namespace AdvancedDecisionMaking
{
   internal class Program
   {
      public static string analyzeCandidateProfile(int age, int experienceYears, string skillLevel, bool hasReferences)
      {
         // Write your code here
         string recommendation = "";

         bool HireImmediately =
         ((age >= 25 && age <= 40) &&
         experienceYears >= 5 &&
         skillLevel == "Expert") ||
         (experienceYears >= 10 && hasReferences);

         bool InterviewFurther =
         (age >= 22 &&
         experienceYears >= 3 &&
         (skillLevel == "Intermediate" || skillLevel == "Beginner")) ||
         (age >= 18 && experienceYears >= 7);

         bool ConsiderInternship =
         (age >= 18 &&
         skillLevel == "Beginner") ||
         (age < 22 && hasReferences);

         if (HireImmediately)
            recommendation = "Hire Immediately";
         else if (InterviewFurther)
            recommendation = "Interview Further";
         else if (ConsiderInternship)
            recommendation = "Consider for Internship";
         else
            recommendation = "Reject";
         return recommendation;
      }

      public static void Main(string[] args)
      {
         int age = 8;
         int experience = 8;
         string skillLevel = "Beginner";
         bool hasReferences = true;

         string result = analyzeCandidateProfile(age, experience, skillLevel, hasReferences);
         Console.WriteLine(result);
      }
   }
}
