using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace ADO_INSERT_RECORD_SP_Demo
{
    class Program
    {
       static SqlConnection cn = new SqlConnection(@"data source=PRAKASHLAPTOP\SQLEXPRESS;initial catalog=AcuStudentDB;Integrated Security=true");

        static void Main(string[] args)
        {
             
            // Inserting a Record into table using Stored procedure 
            //connecting sql server
            
                string name, course;
                Console.WriteLine("enter student name :");
                name = Console.ReadLine();
                Console.WriteLine("Enter course :");
                course = Console.ReadLine();
                AddStudentWithSP(name, course);

                Console.ReadKey();

        }

        private static void AddStudentWithSP(string name,string course)
        {
            try 
            { 
                cn.Open();
                // Console.WriteLine("Connected to SQL server");
                //passing stored procedure name
                SqlCommand cmd = new SqlCommand("sp_AddStudent", cn);
                //specifying that the command type is stored procedure
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Course", course);
                //executing command (callign store procedure)
                int result = cmd.ExecuteNonQuery();
                if (result == 1)
                    Console.WriteLine("Record Saved Successfully..");
                else
                    Console.WriteLine("Record not Saved...!!!");

            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                cn.Close();
            }
        }
    }
}
