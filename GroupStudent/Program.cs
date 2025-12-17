using GroupStudent.Context;
using GroupStudent.Models;

namespace GroupStudent
{
    public class Program
    {
        static void Main(string[] args)
        {
            using AppDbContext context = new AppDbContext();
            while (true)
            {
                Console.WriteLine("Sisteme xos gelmisiniz!");
                Console.WriteLine("1.Group yarat");
                Console.WriteLine("2.Grouplari goster");
                Console.WriteLine("3.Group sil");
                Console.WriteLine("4.Student yarat");
                Console.WriteLine("5.Studentleri goster");
                Console.WriteLine("6.Student sil");
                Console.Write("Oz seciminizi daxil edin.");

                var option = Console.ReadLine();
                switch (option)
                {
                    case "1":
                        CreateGroup();
                        break;
                    case "2":
                        GetAllGroups();
                        break;
                    case "3":
                        DeleteGroup();
                        break;
                    case "4":
                        CreateStudent();
                        break;
                    case "5":
                        GetAllStudents();
                        break;
                    case "6":
                        DeleteStudent();
                        break;
                    default:
                        Console.WriteLine("Yanlis secim daxil etmisiniz!");
                        break;
                }

            }

            void CreateGroup()
            {
                Console.WriteLine("Yaratmaq istediyiniz qrupun adini daxil edin;");
                string name = Console.ReadLine();
                if (name == null || name.Length < 3)
                    Console.WriteLine("Zehmet olmasa duzgun daxil edin.");

                Group group = new Group()
                {
                    Name = name
                };
                context.Groups.Add(group);
                context.SaveChanges();
            }

            void GetAllGroups()
            {
                var groups = context.Groups.ToList();
                foreach (var group in groups)
                {
                    Console.WriteLine(group);
                }
            }

            void DeleteGroup()
            {
                GetAllGroups();
                Console.WriteLine("Silmek istediyiniz groupun adini daxil edin;");
                string name = Console.ReadLine();
                Group group = context.Groups.FirstOrDefault(x => x.Name == name);
                if (group == null)
                {
                    Console.WriteLine("Silmek istediyiniz group movcud deyil.");
                }
                context.Groups.Remove(group);
                context.SaveChanges();
            }

            void CreateStudent()
            {
                Console.WriteLine("Elave etmek istediyiniz telebenin adini qeyd edin.");
                string name = Console.ReadLine();

                Console.WriteLine("Elave etmek istediyiniz telebenin soyadini  qeyd edin.");
                string surname = Console.ReadLine();

                Console.WriteLine("Elave etmek istediyiniz telebenin yasini qeyd edin.");
                int age = int.Parse(Console.ReadLine());

                Console.WriteLine("Elave etmek istediyiniz telebenin grade-ni qeyd edin.");
                int grade = int.Parse(Console.ReadLine());

                Console.WriteLine("Elave etmek istediyiniz telebenin group-nu qeyd edin.");
                int groupId = int.Parse(Console.ReadLine());

                Student student = new Student()
                {
                    Name = name,
                    Surname = surname,
                    Age = age,
                    Grade = grade,
                    GroupId = groupId
                };
                context.Students.Add(student);
                context.SaveChanges();
            }

            void GetAllStudents()
            {
                var students = context.Students.ToList();
                foreach (var student in students)
                {
                    Console.WriteLine(student);
                }
            }

            void DeleteStudent()
            {
                GetAllGroups();
                Console.WriteLine("Silmek istediyiniz student-in adini daxil edin;");
                string name = Console.ReadLine();
                Student student = context.Students.FirstOrDefault(x => x.Name == name);
                if (student == null)
                {
                    Console.WriteLine("Silmek istediyiniz group movcud deyil.");
                }
                context.Students.Remove(student);
                context.SaveChanges();
            }
        }
    }
}
