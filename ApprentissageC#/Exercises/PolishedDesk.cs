namespace PolishedDesk
{
   /// Auteur: Emerick Dorval
   ///  Description: Create a ASCII art desk with a pre determined width and height
   ///  Date: 01-12-2026
   internal class Program
   {
      # region Constants
      #endregion

      # region Global Variables
      #endregion


      #region Methods

      /// Author: Emerick Dorval
      /// Description: Creates de ASCII desk
      /// Date: 01-12-2026
      public static string CreateDesk()
      {
         string? sDesk = "";
         int iRows = 3;
         int iCols = 3;

         for (int i = 0; i < iRows; i++)
         {
            for (int j = 0; j < iCols; j++)
            {
               bool isTopOrBottom = i == 0 || i == iRows - 1;
               bool isLeftOrRight = j == 0 || j == iCols - 1;

               if (isTopOrBottom && isLeftOrRight)
                  sDesk += "+";
               else if (isTopOrBottom)
                  sDesk += "-";
               else if (isLeftOrRight)
                  sDesk += "|";
               else
                  sDesk += "*";
            }
            sDesk += "\n";
         }
         return sDesk;
      }


      #endregion

      /* ###################### MAIN ###################### */
      public static void Main(string[] args)
      {
         Console.WriteLine(CreateDesk());
      }
   }
}
