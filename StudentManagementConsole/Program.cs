using Microsoft.Data.SqlClient;
using System.Security.Cryptography.X509Certificates;

namespace StudentManagementConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString =
             "Server=KULDEEP\\SQLEXPRESS;Database=STUDENTDB;Trusted_Connection=True;TrustServerCertificate=True;";
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    Console.WriteLine(" Database Connected Successfully!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            StudentService Service = new StudentService();
             var choice = 0;
             do
             {
                 Console.WriteLine("===== Student Management =====");
                 Console.WriteLine("1. Add Student");
                 Console.WriteLine("2. Show Students");
                 Console.WriteLine("3. search students");
                 Console.WriteLine("4. update students");
                 Console.WriteLine("5. delete students");
                 Console.WriteLine("6. exit ");

                 Console.WriteLine("enter choice: ");
                 choice = Convert.ToInt32(Console.ReadLine());

                 switch (choice)
                 {
                     case 1:
                         Service.AddStudent();
                         break;

                     case 2:
                         Service.Showstudents();
                         break;

                     case 3:
                         Service.SearchStudent();
                         break;

                     case 4:
                         Service.UpdateStudent();
                         break;

                     case 5:
                         Service.DeleteStudent();
                         break;

                     case 6:
                         Service.Exit();
                         break;
                 }
             }
             while (choice != 6); 
        }
    }
} 
