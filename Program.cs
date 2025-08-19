using System.ComponentModel.Design;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace StudentDataManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            int val;    // doing this to count val of every part of this process.

            do
            {
                
                Utility o1 = new Utility();  // // calling the prompt from class for the user
                val = o1.PromptMessage();

                //for calling generated 8 digit student id for storing into txt
                if (val == 1)
                {
                    Utility o = new Utility();
                    o.CreateRecord();
                    
                  
                }

                //for calling to put mark in the txt file from user 
                else if (val == 2)
                {

                    Console.Write("Enter 8-digit Student ID number: ");
                    string id = Console.ReadLine();

                    string filepath = @"C:\Users\gopal\test folder\" + id + ".txt";

                    if (File.Exists(filepath))
                    {
                        Console.WriteLine("ID matched.");

                        Marks create = new Marks();
                        create.Studentrecord(filepath);
                    }
                    else
                    {
                        Console.WriteLine("Invalid ID. No record found.");
                    }

                }

                //for calling to update another mark from the same class method
                else if (val == 3)
                {


                    Console.Write("Enter 8-digit Student ID number: ");
                    string id = Console.ReadLine();

                    string filepath = @"C:\Users\gopal\test folder\" + id + ".txt";

                    if (File.Exists(filepath))
                    {
                        Console.WriteLine("ID matched.");

                        Marks update = new Marks();    // To work same class method by creating another object of same method.
                        update.Studentrecord(filepath);
                    }
                    else
                    {

                        Console.WriteLine("Invalid ID. No record found.");  // to print if the 8 digit student id is invalid.
                    }
                }

                //for displaying the data of the txt file
                else if (val == 4)
                {
                    Marks display = new Marks();
                    display.ViewMarks();                   
                }

                //for taking exit from this program
                else if (val == 5)
                {
                    Console.WriteLine("EXIT");
                }

            } while (val != 5);
        }  
    }
}
