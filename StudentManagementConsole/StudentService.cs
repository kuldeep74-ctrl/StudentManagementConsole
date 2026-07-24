using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace StudentManagementConsole
{
    public class StudentService
    {

        private List<Student> students = new List<Student>();

        public void AddStudent()
        {
            Student student = new Student();
           
            Console.WriteLine("Enter name : ");
            student.Name = Console.ReadLine();

            Console.WriteLine("Enter age : ");
            student.Age = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter city : ");
            student.City = Console.ReadLine();

            string connectionString =
            "Server=KULDEEP\\SQLEXPRESS;Database=STUDENTDB;Trusted_Connection=True;TrustServerCertificate=True;";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO Students(Name, Age, City) VALUES(@Name, @Age, @City)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Name", student.Name);
                command.Parameters.AddWithValue("@Age", student.Age);
                command.Parameters.AddWithValue("@City", student.City);

                command.ExecuteNonQuery();
            }


            Console.WriteLine("student added sucessfully.");

        }
        public void Showstudents()
        {
            string connectionString =
            "Server=KULDEEP\\SQLEXPRESS;Database=STUDENTDB;Trusted_Connection=True;TrustServerCertificate=True;";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Students";
                SqlCommand command = new SqlCommand(query, connection);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Console.WriteLine($"Id : {reader["Id"]}");
                    Console.WriteLine($"Name : {reader["Name"]}");
                    Console.WriteLine($"Age : {reader["Age"]}");
                    Console.WriteLine($"City : {reader["City"]}");
                    Console.WriteLine("----------------------");
                }
            }
        }
         public void Exit()
        {
            Console.WriteLine("thank you program closed. ");
        }

        public void SearchStudent()
        {
            Console.WriteLine("Enter student Id : ");
            int Id = Convert.ToInt32(Console.ReadLine());

            string connectionString =
            "Server=KULDEEP\\SQLEXPRESS;Database=STUDENTDB;Trusted_Connection=True;TrustServerCertificate=True;";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Students WHERE Id = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", Id);
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    Console.WriteLine($"Id : {reader["Id"]}");
                    Console.WriteLine($"Name : {reader["Name"]}");
                    Console.WriteLine($"Age : {reader["Age"]}");
                    Console.WriteLine($"City : {reader["City"]}");
                }
                else
                {
                    Console.WriteLine("Student not found.");
                }
            }
        }

        public void UpdateStudent()
        {
            Console.WriteLine("Enter student Id : ");
            int Id = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter New Name : ");
            string name = Console.ReadLine();

            Console.WriteLine("Enter New Age : ");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter New City : ");
            string city = Console.ReadLine();

            string connectionString =
            "Server=KULDEEP\\SQLEXPRESS;Database=STUDENTDB;Trusted_Connection=True;TrustServerCertificate=True;";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "UPDATE Students SET Name=@Name, Age=@Age, City=@City WHERE Id=@Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", Id);
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@Age", age);
                command.Parameters.AddWithValue("@City", city);
                int rowsAffected = command.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    Console.WriteLine("Student updated successfully.");
                }
                else
                {
                    Console.WriteLine("Student not found.");
                }
            }
        }

        public void DeleteStudent()
        {
            Console.WriteLine("Enter student Id : ");
            int Id = Convert.ToInt32(Console.ReadLine());

            string connectionString =
           "Server=KULDEEP\\SQLEXPRESS;Database=STUDENTDB;Trusted_Connection=True;TrustServerCertificate=True;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "DELETE FROM students WHERE Id=@Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", Id);

                int rowsAffected = command.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    Console.WriteLine("Student deleted successfully.");
                }
                else
                {
                    Console.WriteLine("Student not found.");
                }
            }

        }
    }
}
