using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _211025
{
    internal class Program
    {
        class StudentManagementException : ApplicationException
        {
            public StudentManagementException() : base("Student management error")
            {
            }
            public StudentManagementException(string msg) : base(msg)
            {
            }
        }

        class InvalidGradeException : StudentManagementException
        {
            public InvalidGradeException() : base("Incorrect assessment")
            {
            }
        }

        class StudentNotFoundException : StudentManagementException
        {
            public StudentNotFoundException() : base("Student not found")
            {
            }
        }

        class InvalidStudentDataException : StudentManagementException
        {
            public InvalidStudentDataException() : base("Incorrect student data")
            {
            }
        }
        class GroupManagementException : ApplicationException
        {
            public GroupManagementException() : base("Group management error")
            {
            }
            public GroupManagementException(string msg) : base(msg)
            {
            }
        }
        class GroupFullException : GroupManagementException
        {
            public GroupFullException() : base("The group is full")
            {
            }
        }
        class InvalidGroupDataException : GroupManagementException
        {
            public InvalidGroupDataException() : base("Invalid group data")
            {
            }
        }
        class TransferFailedException : GroupManagementException
        {
            public TransferFailedException() : base("Student transfer error")
            {
            }
        }

        class Student
        {
            private string FirstName;
            private string SecondName;
            private string Patronymic;
            private string DateOfBirthday;
            private string Address;
            private string PhoneNumber;

            private List<int> tests = new List<int>();
            private List<int> coursework = new List<int>();
            private List<int> exams = new List<int>();

            public Student() { }

            public Student(string firstName, string secondName, string patronymic)
            {
                this.FirstName = firstName;
                this.SecondName = secondName;
                this.Patronymic = patronymic;
            }

            public Student(string firstName, string secondName, string patronymic, string dateOfBirth, string address, string phoneNumber)
                : this(firstName, secondName, patronymic)
            {
                this.DateOfBirthday = dateOfBirth;
                this.Address = address;
                this.PhoneNumber = phoneNumber;
            }

            public void SetName(string firstName)
            {
                if (firstName == "")
                    throw new InvalidStudentDataException();

                this.FirstName = firstName;
            }
            public void SetSurname(string secondName)
            {
                this.SecondName = secondName;
            }
            public void SetPatronymic(string patronymic)
            {
                this.Patronymic = patronymic;
            }
            public void SetAddress(string address)
            {
                this.Address = address;
            }
            public void SetDateOfBirthday(string date)
            {
                this.DateOfBirthday = date;
            }
            public void SetPhoneNumber(string number)
            {
                this.PhoneNumber = number;
            }

            public string GetName()
            {
                return FirstName;
            }
            public string GetSurname()
            {
                return SecondName;
            }
            public string GetPatronymic()
            {
                return Patronymic;
            }
            public string GetAddress()
            {
                return Address;
            }
            public string GetDateOfBirthday()
            {
                return DateOfBirthday;
            }
            public string GetPhoneNumber()
            {
                return PhoneNumber;
            }

            public int GetAverageMark()
            {
                Random r = new Random();
                return r.Next(60, 100);
            }
        }

        class Group
        {
            public string GroupName;
            public string Specialization;
            public int Course;
            public List<Student> Students;

            public Group()
            {
                GroupName = "";
                Specialization = "";
                Course = 1;
                Students = new List<Student>();
            }

            public Group(List<Student> students)
            {
                GroupName = "p41";
                Specialization = "Software development";
                Course = 1;
                Students = new List<Student>(students);
            }

            public Group(Group other)
            {
                GroupName = other.GroupName;
                Specialization = other.Specialization;
                Course = other.Course;

                Students = new List<Student>(other.Students);
            }

            public void ShowStudents()
            {
                Console.WriteLine($"Group: {GroupName}, Specialization: {Specialization}");
                Console.WriteLine("Students:");

                for (int i = 0; i < Students.Count; i++)
                {
                    Student s = Students[i];
                    Console.WriteLine((i + 1) + ". " + s.GetSurname() + " " + s.GetName() + " " + s.GetPatronymic());
                }
                Console.WriteLine();
            }

            public void AddStudent(Student s)
            {
                Students.Add(s);
            }

            public void TransferStudent(Student s, Group newGroup)
            {
                if (Students.Contains(s))
                {
                    Students.Remove(s);
                    newGroup.AddStudent(s);
                }
            }

            public void RemoveFailedStudents()
            {
                for (int i = 0; i < Students.Count; i++)
                {
                    if (Students[i].GetAverageMark() < 70)
                    {
                        Students.RemoveAt(i);
                        i--;
                    }
                }
            }

            public void RemoveWorstStudent()
            {
                if (Students.Count == 0)
                    return;
                int minIndex = 0;
                int minMark = Students[0].GetAverageMark();
                for (int i = 1; i < Students.Count; i++)
                {
                    int mark = Students[i].GetAverageMark();
                    if (mark < minMark)
                    {
                        minMark = mark;
                        minIndex = i;
                    }
                }
                Students.RemoveAt(minIndex);
            }
        }

        static public void Main()
        {
            try
            {
                //throw new StudentNotFoundException();
                //Student s = new Student();
                //s.SetName("");

                #region
                Student s1 = new Student("Аліса", "Нелюб", "Олегівна");
                Student s2 = new Student("Аліса1", "Нелюб1", "Олегівна1");
                Student s3 = new Student("Аліса2", "Нелюб2", "Олегівна2");

                Group g = new Group();
                g.GroupName = "P41";
                g.Specialization = "Software development";
                g.Course = 2;
                g.AddStudent(s1);
                g.AddStudent(s2);
                g.AddStudent(s3);
                g.ShowStudents();
                Console.WriteLine("removing.....");
                g.RemoveWorstStudent();
                g.ShowStudents();
                #endregion

                Console.WriteLine("before RemoveWorstStudent: " + g.Students.Count);
                g.RemoveWorstStudent();
                Console.WriteLine("after RemoveWorstStudent: " + g.Students.Count);

                Console.WriteLine("before RemoveFailedStudents: " + g.Students.Count);
                g.RemoveFailedStudents();
                Console.WriteLine("after RemoveFailedStudents: " + g.Students.Count);
            }
            catch (ApplicationException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
