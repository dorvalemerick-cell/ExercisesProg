namespace EarlyReturns
{
   internal class Program
   {

      #region Constant Variables
      #endregion

      #region Global Variables
      #endregion

      #region Methods
      public static string ProcessPayment(decimal paymentAmmount, decimal accountBalance, bool isAccountLocked)
      {
         // The payment amount must be positive
         // The account balance must be sufficient
         // The account must not be locked

         // "Error: Payment amount must be positive"
         // "Error: Insufficient funds"
         // "Error: Account is locked"

         if (paymentAmmount <= 0)
            return "Error: Payment ammount must be positive";

         if (accountBalance < paymentAmmount)
            return "Error: Insufficient funds";

         if (isAccountLocked)
            return "Error: Account is locked";

         return "Payment processed successfully";
      }
      #endregion

      public static void Main(string[] args)
      {
         decimal paymentAmmount = decimal.Parse(Console.ReadLine());
         decimal accountBalance = decimal.Parse(Console.ReadLine());
         bool isAccountLocked = bool.Parse(Console.ReadLine());

         string resultProcessPayment = ProcessPayment(paymentAmmount, accountBalance, isAccountLocked);
         Console.WriteLine(resultProcessPayment);
      }
   }
}
