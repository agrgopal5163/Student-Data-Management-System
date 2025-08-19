using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace StudentDataManagement
{
    internal class Marks
    {
        public void Studentrecord(string filepath)
        {
            try
            { 
                
                int[] marks = new int[6];    // creating an empty array and storing the value of students from user
                int total = 0;

                Console.WriteLine("Enter marks of 6 subjects:");


                for (int i = 0; i < 6; i++)
                {
                    Console.Write($"Subject {i + 1}: ");  // Creating sub1, sub2, sub3, etc till sub 6 and asking user to insert value which will be in string.  
                    string data = Console.ReadLine();
                    int input;     //  for changing given string input into integer int.

                    if (int.TryParse(data, out input))
                    {
                        Console.WriteLine("Number is valid.");
                        if (input > 0 && input < 100)
                        {
                            marks[i] = input;
                            total += input;
                        }
                        else
                        {
                            Console.WriteLine("but not from 0 to 100, try again");
                            i--;

                        }
                    }
                    else
                    {
                        Console.WriteLine("invalid, try again");
                        i--;
                    }
                }




                double average = total / 6.0;

                Console.WriteLine("Your average is: " + average);

                if (average > 40) 
                { 
                    Console.WriteLine("Congratulation, You are pass!"); 
                }
                else 
                { 
                    Console.WriteLine("Sorry, You are fail!");
                } 

                    StreamWriter writer = new StreamWriter(filepath, true); // Writing the given marks into the txt file.
                
                    writer.WriteLine("Marks:");
                    for (int i = 0; i < marks.Length; i++)
                    {
                        writer.WriteLine($"Subject {i + 1}: {marks[i]}");
                    }
                    writer.WriteLine("Average marks of student is: " + average);

                if (average > 40) 
                { 
                    writer.WriteLine("Congratulation,You are pass."); 
                
                }
                else 
                { 
                    writer.WriteLine("Sorry,You are fail!");
                }

                writer.WriteLine("----------------------");
                    writer.Flush();
                    writer.Close();
                

                Console.WriteLine("Marks saved successfully.");

            }
             
            catch (FileNotFoundException)
            {
                Console.WriteLine("An error occurred while saving marks:");   // if file is not found.
            }



        }


        public void ViewMarks()
        {
           
            Console.WriteLine("Enter student id number");  // verifying the 8 digit Student ID number by writing correct ID number with the help of user.
            int id = int.Parse(Console.ReadLine());

            string filepath = @"C:\Users\gopal\test folder\" + id + ".txt";    // txt file existing filepath and id is the input of user.

            if (File.Exists(filepath))
            { 

                Console.WriteLine("-------STUDENT RECORDS----------");  //if id match with the file name of txt then this will process further continue.

                StreamReader sr = new StreamReader(filepath);
                string content = sr.ReadToEnd();
                Console.WriteLine(content);
                sr.Close();
            }
            else
            { 
                // 

                Console.WriteLine("Sorry! ID not found, Please enter correct ID number");   // if id did not match then, this will display.

            }

        }

    }  
}
