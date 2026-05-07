using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;
using System.Globalization;
namespace ConnectingWithDb
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (SqlConnection cn = new SqlConnection(@"Server=ACU-HYD-LT-1915\SQLEXPRESS;Database=DEMO_DB;Trusted_Connection=True;"))
            {
                cn.Open();
                Console.WriteLine("Connected to SQL Server");
                StudentRepo student = new StudentRepo(cn);

                while (true)
                {
                    Console.WriteLine("Select the operation you want to do: ");
                    Console.WriteLine(" 1. Insert\n" +
                        "2. View\n" +
                        "3. Update\n" +
                        "4. Delete\n" +
                        "5. Exit");

                    int operation = Int32.Parse(Console.ReadLine());
                    switch (operation)
                    {
                        case 1:
                            student.AddStudent();
                            break;
                        case 2:
                            student.DisplayAllStudents();
                            break;
                        case 3:
                            student.Update();
                            break;
                        case 4:
                            student.Delete();
                            break;
                        case 5:
                            return;
                        default:
                            Console.WriteLine("Enter a Valid Number");
                            break;

                    }
                }


         
            }
        }
    }
}
