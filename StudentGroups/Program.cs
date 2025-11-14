using StudentGroups.Models;

namespace StudentGroups
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== Student yaradılması =====");

            Console.Write("Fullname: ");
            string FullName = Console.ReadLine();

            Console.Write("Point: ");
            double Point = double.Parse(Console.ReadLine());
            Student student = new Student(FullName, Point );

            Group group = null;

            
            while (true)
            {
                Console.WriteLine("\n===== Main Menu =====");
                Console.WriteLine("1. Show info (User məlumatları)");
                Console.WriteLine("2. Create new group");
                Console.Write("Seçim edin: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    student.ShowInfo();
                }
                else if (choice == "2")
                {
                    Console.WriteLine("\n===== Yeni Group yaradılması =====");
                    int groupNo;
                    while (!int.TryParse(Console.ReadLine(), out groupNo))
                    {
                        Console.Write("Düzgün qrup nömrəsi daxil edin: ");
                    }

                    Console.Write("StudentLimit: ");
                    int studentLimit;
                    while (!int.TryParse(Console.ReadLine(), out studentLimit))
                    {
                        Console.Write("Düzgün limit daxil edin: ");
                    }

                    group = new Group(groupNo, studentLimit);
                    Console.WriteLine($"Group {group.GroupNo} yaradıldı. Limit: {group.StudentLimit}");

                    break; 
                }
                else
                {
                    Console.WriteLine("Yanlış seçim, yenidən cəhd edin.");
                }
            }

            
            while (true)
            {
                Console.WriteLine("\n===== Group Menu =====");
                Console.WriteLine("1. Show all students");
                Console.WriteLine("2. Get student by id");
                Console.WriteLine("3. Add student");
                Console.WriteLine("0. Quit");
                Console.Write("Seçim edin: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        group.GetAllStudents();
                        break;

                    case "2":
                        Console.Write("Axtarmaq istədiyiniz student Id: ");
                        int id;
                        if (int.TryParse(Console.ReadLine(), out id))
                        {
                            group.GetStudent(id);
                        }
                        else
                        {
                            Console.WriteLine("Yanlış Id formatı.");
                        }
                        break;

                    case "3":
                        Console.WriteLine("\n===== Yeni Student yaradılması =====");

                        Console.Write("FullName: ");
                        string fullName = Console.ReadLine();

                        Console.Write("Point: ");
                        double point;
                        while (!double.TryParse(Console.ReadLine(), out point))
                        {
                            Console.Write("Düzgün bal daxil edin: ");
                        }

                        Student newStudent = new Student(fullName, point);
                        group.AddStudent(newStudent);
                        break;

                    case "0":
                        Console.WriteLine("Program bitdi.");
                        return;

                    default:
                        Console.WriteLine("Yanlış seçim, yenidən cəhd edin.");
                        break;
                }
            }
        }
    }
}
    

