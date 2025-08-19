using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentDataManagement
{    
    internal class Utility
    {   
        public int PromptMessage()
        {

            //Prompt message is given to view the options for the user.

            Console.WriteLine("MENU");
            Console.WriteLine("Press 1 To Create New Student Record");
            Console.WriteLine("Press 2 To Enter Student Marks");
            Console.WriteLine("Press 3 To Update Student Marks");
            Console.WriteLine("Press 4 To Display Marks Card of Student");
            Console.WriteLine("Press 5 To EXIT");

            //here this will ask for the Utility to the user and  that value will return to the main stream.

            int val = int.Parse(Console.ReadLine());
            return val;
        }


        public static int idgenerator()
        {
        
            Random rnd = new Random();    // Syntax for creating the 8 digit student ID number.
            int no = rnd.Next(10000000, 99999999);

            return no;

        }


        public void CreateRecord()
        {  
            int id = idgenerator();    // taking idgenerator as its static and used anywhere in this class.



            string randomstring = id.ToString();             // for changing int idgenerated into string for further process.


           
            string filepath = @"C:\Users\gopal\test folder\" + randomstring + ".txt";      // for saving txt file by using 8 digit Student ID number.

           
            Console.WriteLine("Student ID is created");                      
            Console.WriteLine("Your ID number is: " + randomstring);

            Console.WriteLine("Enter a student name");
            string name = Console.ReadLine();


           
            StreamWriter writer = new StreamWriter(filepath, true);      // storing the name and id of the student in the txt
            writer.WriteLine("ID: " + randomstring);
            writer.WriteLine("Enter a student name: " + name);
            writer.Flush();
            writer.Close();
        }
    }
}
