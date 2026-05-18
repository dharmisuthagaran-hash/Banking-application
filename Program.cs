using System.ComponentModel.Design;

namespace Banking_Application_Question
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* Console.WriteLine("========================");
              Console.WriteLine("WelCome to the HNB Bank!");
              Console.WriteLine("========================");
              Console.WriteLine();
              Console.WriteLine("====================");
              Console.WriteLine("   MyBank USER Name  ");
              Console.WriteLine("====================");
              Console.WriteLine("Welcome to MyBank!");
              Console.WriteLine("====================");

              string bankName = "HNB";
              Console.WriteLine("====================");
              Console.WriteLine("   " + bankName + "   ");
              Console.WriteLine("====================");
              Console.WriteLine("Welcome to " + bankName + "!");


              string accountHolderName = "Nagarasa Tharseka";
              Console.WriteLine("Account holder name: " + accountHolderName);

              int accountNumber = 1125468556;
              Console.WriteLine("Account Number " + accountNumber  );

              decimal AccountBalance = 235000.00m;
              Console.WriteLine("Account Balance " + AccountBalance);



              //decimal accountBalance = 1500.75m;

              //int accountBalanceInCents = 150075; 

              Console.WriteLine(" account holder name: Nagarasa Tharseka " );

              Console.WriteLine("Account Holder: " + accountHolderName);


              decimal currentBalance = 25000.25m;
              Console.WriteLine("Current Balance: " + currentBalance);
            
            Console.WriteLine("Enter your name: ");
            string accountHolderName = Console.ReadLine();

           Console.WriteLine("Account Holder: " + accountHolderName);


            Console.WriteLine("Please Enter Your Name: ");
            string Name = Console.ReadLine();

            Console.WriteLine(Name);
        
            Console.Write("Enter your name: ");
            string accountHolderName = Console.ReadLine();

            Console.WriteLine("Account Holder: " + accountHolderName);

            Console.Write("Enter your name: ");
            string accountHolderName = Console.ReadLine();

            Console.WriteLine("Hello, " + accountHolderName + "! Welcome to HNB.");
            
            string accountHolder = "Logihan";
            string bankName = "HNB";
            int accountNumber = 123456;
            double balance = 250000.25;

            Console.WriteLine("Account Holder: " + accountHolder);
            Console.WriteLine("Bank Name: " + bankName);
            Console.WriteLine("AccountNumber: " + accountNumber);
            Console.WriteLine("Balance: Rs." + balance);
            Console.ReadLine();
            Console.ReadKey();
            

            string accountHolder = "Logihan";
            int accountNumber = 123456;
            double balance = 250000.25;

            Console.WriteLine("Account Holder: " + accountHolder);
            Console.WriteLine("AccountNumber: " + accountNumber);
            Console.WriteLine("Balance: Rs." + balance);
            

            double balance = 250000.755;
            Console.WriteLine("Balance: Rs." + balance. ToString("f2"));

      

            Console.WriteLine($"Balance: Rs. {balance:f2}");
            
            Console.Clear();
            
            string accountHolder = "Logihan";
            int accountNumber = 123456;
            double balance = 250000.25;

            Console.WriteLine("---Account Details---");
            Console.WriteLine("---------------------");
            Console.WriteLine("Account Holder: " + accountHolder);

            Console.WriteLine("AccountNumber: " + accountNumber);
            Console.WriteLine("Balance: Rs." + balance.ToString("f2"));
            


            Console.WriteLine("---Banking App Menu---");
            Console.WriteLine("1. Create Account");
            Console.WriteLine("2. Deposit Money");
            Console.WriteLine("3. Withdraw Money");
            Console.WriteLine("4. Check Money");
            Console.WriteLine("5. Veiw Account Details");
            Console.WriteLine("6. Transfer Money");
            Console.WriteLine("7. Transaction History");
            Console.WriteLine("8. Chenge PIN");
            Console.WriteLine("9. Exit");
            

            Console.WriteLine("---Banking App Menu---");
            Console.WriteLine("1. Create Account");
            Console.WriteLine("2. Deposit Money");
            Console.WriteLine("3. Withdraw Money");
            Console.WriteLine("4. Check Money");
            Console.WriteLine("5. Exit");

            Console.Write("Enter Your Choice: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("You Selected Option " + choice);
            


            Console.Write("Enter Your Option: ");
            int option = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Selected Option " + option);
            

            Console.WriteLine("Enter Your Option");
            int option = Convert.ToInt32(Console.ReadLine());
            if (option == 1)
            {
                Console.WriteLine("Veiwing Account Details...");
            }
            else if (option == 2)
            {
                Console.WriteLine("Checking Balance...");
            }
            else if (option == 3)
            {
                Console.WriteLine("Depoditing Money...");
            }
            else
            {
                Console.WriteLine("Invalid Option");
            }
            
            string accountHolder = "Logihan";
            int accountNumber = 123456;
            double balance = 250000.25;

            Console.WriteLine("Enter Your Option");
            int option = Convert.ToInt32(Console.ReadLine());

            if (option == 1)
            {
                Console.WriteLine("---Account Details---");

                Console.WriteLine("Account Holder: " + accountHolder);

                Console.WriteLine("AccountNumber: " + accountNumber);
                Console.WriteLine("Balance: Rs." + balance.ToString("f2"));

            }
            else
            {
                Console.WriteLine("Invalid Option");
            }
            

            double balance = 250000.255;

            Console.WriteLine("Enter Your Option");
            int option = Convert.ToInt32(Console.ReadLine());

            if (option == 2)
            {
                Console.WriteLine("Balance: Rs." + balance.ToString("f2"));
            }
           
            double balance = 50000;
            Console.WriteLine("Enter Your Option");
            int option = Convert.ToInt32(Console.ReadLine());
            if (option == 4)
            {
                Console.WriteLine("Enter withdraw Amount");
                double withdraw = Convert.ToDouble(Console.ReadLine());

                balance = balance + withdraw;
                Console.WriteLine("withdraw SuccessFull");
                Console.WriteLine("Remaining Balance: Rs. " + balance.ToString("f2"));
            }
            
            
            string accountHolder = "Logihan";
            string bankName = "HNB";
            int accountNumber = 123456;
            double balance = 250000.25;
            double Deposit = 50000.00;
            double withdraw = 5000;
            double newBalance = balance + Deposit - withdraw;

            Console.WriteLine("Enter Your Choice:"  );
            int Choice = Convert.ToInt32(Console.ReadLine());
            if (Choice == 1)
            {
                Console.WriteLine("account Details  " + accountHolder + "-" + accountNumber + " " + balance);
            }
            else if (Choice == 2)
            {
                Console.WriteLine("Balance" + newBalance );
            }
            else if (Choice == 3)
            {
                Console.WriteLine("Deposit");
            }
            else if (Choice == 4)
            {
                Console.WriteLine("Withraw");
            }
            else
            {
                Console.WriteLine("Invalid Choice");
            }
            

             Console.WriteLine("Enter Your Choice:");
            int Choice = Convert.ToInt32(Console.ReadLine());
            switch (Choice)
            {
                case 1:
                    Console.WriteLine("Account Details");
                    break;
                case 2:
                    Console.WriteLine("Balance");
                    break;
                case 3:
                    Console.WriteLine("Deposit");
                    break;
                case 4:
                    Console.WriteLine("Withdraw");
                    break;
                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }
            */

            /*string accountHolder = "Logihan";
            string bankName = "HNB";
            int accountNumber = 123456;
            double balance = 250000.25;
            double Deposit = 50000.00;
            double withdraw = 5000;
            double newBalance = balance + Deposit - withdraw;
            */
            /*
            Console.WriteLine("Enter Deposit Amount");
            double depositAmount= Convert.ToDouble(Console.ReadLine());


            Console.WriteLine("Deposit amount entered: " + depositAmount);
*/

            /*Console.WriteLine("Enter deposit amount: ");
              string input = Console.ReadLine();
              decimal depositAmount = Convert.ToDecimal(input);
            */
            /* decimal depositAmount = 500;
             if (depositAmount >0)
             {
                 Console.WriteLine("Valid Deposit Amount");
             }
             else
             {
                 Console.WriteLine("Deposit Amount Must be greater than zero");
             }
             */

            /* decimal currentBalance = 1000;
             decimal depositAmount = 500;

             currentBalance = currentBalance + depositAmount;

             Console.WriteLine("New Balance: " + currentBalance);
         }
            */

            /*   decimal currentBalance = 1000;
               decimal depositAmount = 500;

               // Add deposit to balance
               currentBalance += depositAmount;

               // Show updated balance
               Console.WriteLine("Updated Balance: " + currentBalance);
            */
            /* decimal currentBalance = 1000;
             decimal depositAmount = 500;

             // Add deposit to balance
             currentBalance += depositAmount;

             // Show updated balance
             Console.WriteLine("Updated Balance: " + currentBalance);
 */
            /*
                        if (depositAmount > 0)
                        {
                            currentBalance += depositAmount;
                            Console.WriteLine("Updated Balance: " + currentBalance);
                        }
                        else
                        {
                            Console.WriteLine("Deposit amount must be greater than zero");
                        }
                        */
            /*
                        Console.Write("Please enter the withdrawal amount: ");

                        decimal withdrawalAmount = Convert.ToDecimal(Console.ReadLine());
                    }
                    */
            /* decimal withdrawalAmount = 300;

             if (withdrawalAmount > 0)
             {
                 Console.WriteLine("Valid withdrawal amount");
             }
             else
             {
                 Console.WriteLine("Withdrawal amount must be greater than zero");
             }
             */

            /*
            decimal currentBalance = 1000;
            decimal withdrawalAmount = 500;

            if (withdrawalAmount <= currentBalance)
            {
                Console.WriteLine("Sufficient balance");
            }
            else
            {
                Console.WriteLine("Insufficient balance");
            }
            */

            /* decimal currentBalance = 1000;
             decimal withdrawalAmount = 300;

             // Subtract withdrawal amount from balance
             currentBalance = currentBalance - withdrawalAmount;

             Console.WriteLine("Remaining Balance: " + currentBalance);
            */

            /* decimal currentBalance = 1000;
             decimal withdrawalAmount = 200;

             currentBalance -= withdrawalAmount;

             Console.WriteLine("Remaining Balance: " +  currentBalance);
            */

            /*  decimal currentBalance = 1000;
              decimal withdrawalAmount = 1200;

              if (currentBalance <= withdrawalAmount)
              {
                  currentBalance -= withdrawalAmount;
                  Console.WriteLine("Withdrawal Successfull");
                  Console.WriteLine("remaining Balance: " + currentBalance);
              }
              else
              {
                  Console.WriteLine("Insufficeient balance ");

              }
              */
 
            
                int choice = 0;

                while (choice != 3) // 3 = Exit
                {
                    Console.WriteLine("=== MENU ===");
                    Console.WriteLine("1. Deposit");
                    Console.WriteLine("2. Withdraw");
                    Console.WriteLine("3. Exit");

                    Console.Write("Enter your choice: ");

                    choice = Convert.ToInt32(Console.ReadLine());

                    if (choice == 1)
                    {
                        Console.WriteLine("Deposit selected");
                    }
                    else if (choice == 2)
                    {
                        Console.WriteLine("Withdraw selected");
                    }
                    else if (choice == 3)
                    {
                        Console.WriteLine("Exiting program...");
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice");
                    }

                    Console.WriteLine();
                }
            }
        }
    }

    

