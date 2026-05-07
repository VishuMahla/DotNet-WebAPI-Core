using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ConnectingWithDb
{
    internal class StudentRepo
    {

        private SqlConnection cn;
        public StudentRepo(SqlConnection con)
        {
            cn = con;
        }

        public void AddStudent()
        {
            Console.WriteLine("Write name");
            string name = Console.ReadLine();
            Console.WriteLine("Write roll");
            int roll = Int32.Parse(Console.ReadLine());
            string query = $"INSERT INTO Students(Name, Age) VALUES ('{name}', {roll})";

            SqlCommand sqlcmd = new SqlCommand(query, cn);
            int rowsEffected = sqlcmd.ExecuteNonQuery();
            Console.WriteLine("No of rows effected : " + rowsEffected);
        }

        public void DisplayAllStudents()
        {
            string query = "SELECT * FROM Students";
            SqlCommand sqlcmd = new SqlCommand(query, cn);
            SqlDataReader students = sqlcmd.ExecuteReader();
            while (students.Read())
            {
                int id = students.GetInt32(0);
                string name = students.GetString(1);
                int roll = students.GetInt32(2);
                Console.WriteLine("Id: " + id + " Name: " + name + " Roll: " + roll);
            }
            students.Close();
        }

        public void Update()
        {
            Console.WriteLine("Enter the column you want to update: name or age ");
            string colName = Console.ReadLine().ToLower();
            Console.WriteLine("Enter the id you want to update");
            int id = Int32.Parse(Console.ReadLine());
            Console.WriteLine("Enter the updated value");

            string query = null;
            if (colName == "name")
            {
                string newName = Console.ReadLine();
                query = $"UPDATE Students SET name = '{newName}'  WHERE id =  '{id}'";
            }
            else
            {
                int newAge = Int32.Parse(Console.ReadLine());
                query = $"UPDATE Students SET age = '{newAge}'  WHERE id =  '{id}'";
            }

                SqlCommand sqm = new SqlCommand(query, cn);
                int rowChanged = sqm.ExecuteNonQuery();
                Console.WriteLine("Rows Effected : " + rowChanged);
        }

        public void Delete()
        {
            Console.WriteLine("Enter the id you want to delete");
            int id = Int32.Parse(Console.ReadLine());
            string query = $"DELETE FROM Students WHERE ID = '{id}'";
            SqlCommand sqm = new SqlCommand(query, cn);

            int rowChanged = sqm.ExecuteNonQuery();
            Console.WriteLine("Rows Effected : " + rowChanged);

        }
    }
}
