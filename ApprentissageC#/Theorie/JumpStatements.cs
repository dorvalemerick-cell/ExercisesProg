namespace JumpStatements
{
   internal class Program
   {
      #region Methods
      public static void ProcessCommand(string command)
      {
         // if the command is "start", print "Starting process" and then go to the "end" label
         // If the command is "stop", print "Stopping process" and then go to the "end" label
         // If the command is "pause", print "Pausing process" and then go to the "end" label
         // If the command is anything else, print "Unknown command" and then go to the "end" label
         // At the "end" label, print “Command processed”


         switch (command)
         {
            case "start":
               Console.WriteLine("Starting process");
               goto end;
            case "stop":
               Console.WriteLine("Stopping process");
               goto end;
            case "pause":
               Console.WriteLine("Pausing process");
               goto end;
            default:
               Console.WriteLine("Unknown command");
               goto end;
         }

      end:
         Console.WriteLine("Command processed");
      }


      public static void NavigateMaze(int startPosition)
      {
         goto entrance;
         entrance:
            switch (startPosition)
            {
               case 1:
                  goto pathA;
               case 2:
                  goto pathB;
               case 3:
                  goto pathC;
               default:
                  Console.WriteLine("Invalid start position");
                  break;
            }



         pathA:
            Console.WriteLine("Taking left path");
            goto junction;

         pathB:
            Console.WriteLine("Taking middle path");
            goto deadEnd;

         pathC:
            Console.WriteLine("Taking right path");
            goto exit;

         junction:
            Console.WriteLine("Reached a junction");
            goto exit;

         deadEnd:
            Console.WriteLine("Hit a wall ! Going back to entrance");
            startPosition = 1;
            goto entrance;

         exit:
            Console.WriteLine("Maze complete!");

      }
      #endregion
      public static void Main(string[] args)
      {
         // string command = Console.ReadLine();
         // ProcessCommand(command);

         int startPosition = 2;

         NavigateMaze(startPosition);


      }
   }
}
