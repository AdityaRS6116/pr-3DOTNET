using System;

namespace ExpenseManagement
{
    class Expense
    {
        public int ExpenseId;
        public string ExpenseName;
        public double Amount;
        public string PaymentType;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Expense[] exp = new Expense[100];
            int count = 0;
            int choice;

            do
            {
                Console.WriteLine("\n===== EXPENSE MANAGEMENT SYSTEM =====");
                Console.WriteLine("1. Add Expense");
                Console.WriteLine("2. View Expenses");
                Console.WriteLine("3. Total Expense");
                Console.WriteLine("4. Exit");
                Console.Write("Enter Your Choice: ");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:

                        exp[count] = new Expense();

                        Console.Write("Enter Expense ID: ");
                        exp[count].ExpenseId = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter Expense Name: ");
                        exp[count].ExpenseName = Console.ReadLine();

                        Console.Write("Enter Expense Amount: ");
                        exp[count].Amount = Convert.ToDouble(Console.ReadLine());

                        Console.Write("Enter Payment Type (Cash/Card/UPI): ");
                        exp[count].PaymentType = Console.ReadLine();

                        count++;

                        Console.WriteLine("Expense Added Successfully.");
                        break;

                    case 2:

                        if (count == 0)
                        {
                            Console.WriteLine("No Expense Found.");
                        }
                        else
                        {
                            Console.WriteLine("\n------ Expense List ------");

                            for (int i = 0; i < count; i++)
                            {
                                Console.WriteLine("----------------------------");
                                Console.WriteLine("Expense ID     : " + exp[i].ExpenseId);
                                Console.WriteLine("Expense Name   : " + exp[i].ExpenseName);
                                Console.WriteLine("Amount         : " + exp[i].Amount);
                                Console.WriteLine("Payment Type   : " + exp[i].PaymentType);
                            }
                        }
                        break;

                    case 3:

                        double total = 0;

                        for (int i = 0; i < count; i++)
                        {
                            total += exp[i].Amount;
                        }

                        Console.WriteLine("Total Expense = " + total);
                        break;

                    case 4:

                        Console.WriteLine("Thank You...");
                        Console.WriteLine("Program Exited Successfully.");
                        break;

                    default:

                        Console.WriteLine("Invalid Choice.");
                        break;
                }

            } while (choice != 4);

            Console.ReadKey();
        }
    }
}