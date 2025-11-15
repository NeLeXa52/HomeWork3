using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace HomeWork1
{
    public struct BirthDate
    {
        public int day;
        public int month;
        public int year;

        public bool IsLeapYear => year % 4 == 0 && (year % 100 != 0 || year % 400 == 0);
        public static bool IsValidDate(int day, int month, int year)
        {
            if (day < 1 || day > 31)
            {
                return false;
            }
            if (month < 1 || month > 12)
            {
                return false;
            }
            if (year < 1930 || year > DateTime.Now.Year)
            {
                return false;
            }
            return true;
        }

        public BirthDate(int day, int month, int year)
        {
            this.day = day;
            this.month = month;
            this.year = year;

            if (!IsValidDate(day, month, year))
            {
                throw new ArgumentException("Порожня дата");
            }
        }

        public int Day
        {
            get => day;
            set
            {
                if (value < 1 || value > 31)
                    throw new ArgumentException("День повинен бути від 1 до 31");
                day = value;
            }
        }
        public int Month
        {
            get => month;
            set
            {
                if (value < 1 || value > 12)
                    throw new ArgumentException("Місяць повинен бути від 1 до 12");
                month = value;
            }
        }
        public int Year
        {
            get => year;
            set
            {
                if (value < 1930 || value > DateTime.Now.Year)
                    throw new ArgumentException("Рік повинен бути від 1930 до поточного");
                year = value;
            }
        }
        public override string ToString()
        {
            return $"Дата: {Day}.{Month}.{Year}";
        }
    }
    public class Student
    {
        public string name;
        public string surname;
        public string lastName;
        public BirthDate birthDate;
        public string address;
        public string phoneNumber;

        public List<int> creditGrades;
        public List<int> courseWorkGrades;
        public List<int> examGrades;

        public Student()
        {
            lastName = string.Empty;
            name = string.Empty;
            surname = string.Empty;
            birthDate = new BirthDate(01, 01, 2000);
            address = string.Empty;
            phoneNumber = string.Empty;
            creditGrades = new List<int>();
            courseWorkGrades = new List<int>();
            examGrades = new List<int>();
        }

        public Student(string lastName, string name, string surname, BirthDate birthDate)
        : this()
        {
            this.lastName = lastName;
            this.name = name;
            this.surname = surname;
            this.birthDate = birthDate;
        }

        public Student(string lastName, string name, string surname, BirthDate birthDate,
            string address, string phoneNumber) : this()
        {
            this.lastName = lastName;
            this.name = name;
            this.surname = surname;
            this.birthDate = birthDate;
            this.address = address;
            this.phoneNumber = phoneNumber;
            //this.creditGrades = creditGrades;
            //this.courseWorkGrades = courseWorkGrades;
            //this.examGrades = examGrades;
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (value != null)
                {
                    name = value;
                }
                else
                {
                    name = string.Empty;
                    Console.WriteLine("Ім'я не може бути пустим");
                }
            }
        }
        public string Surname
        {
            get { return surname; }
            set
            {
                if (value != null)
                {
                    surname = value;
                }
                else
                {
                    surname = string.Empty;
                    Console.WriteLine("По батькові не може бути пустим");
                }
            }
        }

        public string LastName
        {
            get { return lastName; }
            set
            {
                if (value != null)
                {
                    lastName = value;
                }
                else
                {
                    surname = string.Empty;
                    Console.WriteLine("Призвіще не може бути пустим");
                }
            }
        }
        public BirthDate BirthDate
        {
            get { return birthDate; }
            set { birthDate = value; }
        }
        public void SetBirthDate(int day, int month, int year)
        {
            birthDate = new BirthDate(day, month, year);
        }
        public string Address
        {
            get { return address; }
            set
            {
                if (value != null)
                {
                    address = value;
                }
                else
                {
                    address = string.Empty;
                    Console.WriteLine("Адреса не може бути пустим");
                }
            }

        }
        public string PhoneNumber
        {
            get { return phoneNumber; }
            set
            {
                if (string.IsNullOrEmpty(value) || value != null)
                {
                    phoneNumber = value ?? string.Empty;
                }
                else
                {
                    throw new Exception("Номер телефону не може бути пустим");
                }
            }
        }

        public List<int> getCreditGrades()
        {
            return creditGrades;
        }
        public List<int> getCourseWorkGrades()
        {
            return courseWorkGrades;
        }
        public List<int> getExamGrades()
        {
            return examGrades;
        }

        public void addCreditGrade(int grade)
        {
            if (grade >= 0 || grade <= 100)
            {
                creditGrades.Add(grade);
            }
            else
            {
                Console.WriteLine("Оцінка повинна бути в діапазоні від 0 до 100");
            }
        }
        public void addCourseWorkGrade(int grade)
        {
            if (grade >= 0 || grade <= 100)
            {
                courseWorkGrades.Add(grade);
            }
            else
            {
                Console.WriteLine("Оцінка повинна бути в діапазоні від 0 до 100");
            }
        }
        public void addExamGrade(int grade)
        {
            if (grade >= 0 || grade <= 100)
            {
                examGrades.Add(grade);
            }
            else
            {
                Console.WriteLine("Оцінка повинна бути в діапазоні від 0 до 100");
            }
        }

        public void ClearCreditGrades()
        {
            creditGrades.Clear();
        }
        public void ClearCourseWorkGrades()
        {
            courseWorkGrades.Clear();
        }
        public void ClearExamGrades()
        {
            examGrades.Clear();
        }

        public void DisplayStudentInfo()
        {
            Console.WriteLine("=== Інформація про студента ===");
            Console.WriteLine($"Прізвище: {lastName}");
            Console.WriteLine($"Ім'я: {name}");
            Console.WriteLine($"По батькові: {surname}");
            Console.WriteLine($"Дата народження: {birthDate:dd.MM.yyyy}");
            Console.WriteLine($"Адреса: {address}");
            Console.WriteLine($"Телефон: {phoneNumber}");

            Console.WriteLine($"Оцінки за заліки: {string.Join(", ", creditGrades)}");
            Console.WriteLine($"Оцінки за курсові роботи: {string.Join(", ", courseWorkGrades)}");
            Console.WriteLine($"Оцінки за іспити: {string.Join(", ", examGrades)}");

        }
        public string GetStudentInfo()
        {
            return $"Студент: {lastName} {name} {surname}\n" +
                   $"Дата народження: {birthDate:dd.MM.yyyy}\n" +
                   $"Адреса: {address}\n" +
                   $"Телефон: {phoneNumber}\n" +
                   $"Заліки: {string.Join(", ", creditGrades)}\n" +
                   $"Курсові: {string.Join(", ", courseWorkGrades)}\n" +
                   $"Іспити: {string.Join(", ", examGrades)}";
        }

        public double GetAverageGrade()
        {
            var totalGrades = creditGrades.Concat(courseWorkGrades).Concat(examGrades).ToList();
            return totalGrades.Count > 0 ? totalGrades.Average() : 0;
        }

        public static bool operator ==(Student lefr, Student right)
        {
            if (lefr is null || right is null) return false;
            if (ReferenceEquals(lefr, right)) return true;
            return Math.Abs(lefr.GetAverageGrade() - right.GetAverageGrade()) < 0.001;
        }

        public static bool operator !=(Student lefr, Student right)
        {
            return !(lefr == right);
        }

        public override bool Equals(object? obj)
        {
            if (obj is not Student whoIsIt || whoIsIt is null) return false;
            return base.Equals(obj);
        }

        public override int GetHashCode()
        {
            return GetAverageGrade().GetHashCode();
        }

        public string FullName
        {
            get 
            {
                if (string.IsNullOrEmpty(Surname))
                {
                    return $"{LastName} {Name}";
                }
                else
                {
                    return $"{LastName} {Name} {Surname}";
                }

            }
        }

        public class AverageGradeComparer : IComparer<Student>
        {
            public int Compare(Student? one, Student? two)
            {
                if (one is null || two is null) throw new ArgumentNullException("надати нормальні об'єкти, а не порожні посилання");
                int gradeComparison = one.GetAverageGrade().CompareTo(two.GetAverageGrade());
                if (gradeComparison != 0) return gradeComparison;

                return string.Compare(one.FullName, two.FullName, StringComparison.Ordinal);

            }
        }
        public class LastNameCompare : IComparer<Student>
        {
            public int Compare(Student? one, Student? two)
            {
                if (one is null || two is null) throw new ArgumentNullException("надати нормальні об'єкти, а не порожні посилання");
                int surnameComparison = string.Compare(one.Surname, two.Surname, StringComparison.OrdinalIgnoreCase);
                if (surnameComparison != 0) return surnameComparison;

                int nameComparison = string.Compare(one.Name, two.Name, StringComparison.OrdinalIgnoreCase);
                if (nameComparison != 0) return nameComparison;

                return string.Compare(one.LastName, two.LastName, StringComparison.OrdinalIgnoreCase);
            }
        }
        public class AverageGradeDescendingComparer : IComparer<Student>
        {
            public int Compare(Student? one, Student? two)
            {
                if (one is null || two is null) throw new ArgumentNullException("надати нормальні об'єкти, а не порожні посилання");
                int gradeComparison = two.GetAverageGrade().CompareTo(one.GetAverageGrade());
                if (gradeComparison != 0) return gradeComparison;
                return string.Compare(one.FullName, two.FullName, StringComparison.Ordinal);

            }
        }

        public static AverageGradeComparer ByAverageGradeComparer => new AverageGradeComparer();
        public static LastNameCompare ByLastNameComparer => new LastNameCompare();
        public static AverageGradeDescendingComparer ByAverageGradeDescendingComparer => new AverageGradeDescendingComparer();
    }
    public class Group : IEnumerable<Student>
    {
        public List<Student> students;
        private string groupName;
        private string specialization;
        private int courseNumber;

        public List<Student> Students => new List<Student>(students);
        public int StudentCount => students.Count;
        public string GroupName
        {
            get { return groupName; }
            set
            {
                if (value != null)
                    groupName = value;
                else
                    groupName = string.Empty;
            }
        }
        public string Specialization
        {
            get { return specialization; }
            set
            {
                if (value != null)
                    specialization = value;
                else
                    specialization = string.Empty;
            }
        }
        public int CourseNumber
        {
            get { return courseNumber; }
            set { courseNumber = value >= 1 && value <= 6 ? value : 0; }
        }

        public Group()
        {
            students = new List<Student>();
            groupName = string.Empty;
            specialization = string.Empty;
            courseNumber = 1;
        }

        public Group(Student[] arrayStudents)
        {
            students = new List<Student>() ?? arrayStudents.ToList();
            groupName = string.Empty;
            specialization = string.Empty;
            courseNumber = 1;
        }

        public Group(Group otherGroup)
        {
            students = new List<Student>(otherGroup.students);
            groupName = otherGroup.groupName;
            specialization = otherGroup.specialization;
            courseNumber = otherGroup.courseNumber;
        }

        public void ShowAllStudents()
        {
            Console.WriteLine($"=== Група: {groupName} ===");
            Console.WriteLine($"Спеціалізація: {specialization}");
            Console.WriteLine($"Курс: {courseNumber}");
            Console.WriteLine("Список студентів:");

            if (students.Count == 0)
            {
                Console.WriteLine("Група порожня");
                return;
            }

            var sortedStudents = new List<Student>(students);
            sortedStudents.Sort((s1, s2) => string.Compare(s1.lastName, s2.lastName));

            for (int i = 0; i < sortedStudents.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {sortedStudents[i].lastName} {sortedStudents[i].name}");
            }
            Console.WriteLine();
        }

        public void AddStudent(Student student)
        {
            if (student is null)
                return;
            students.Add(student);
        }

        public bool RemoveStudent(Student student)
        {
            return students.Remove(student);
        }
        public void EditStudent(int index, string lastName, string name, string surname, BirthDate birthDate, string address, string phoneNumber)
        {
            if (index < 0 && index >= students.Count)
            {
                throw new Exception("Індекс за межами");
            }

            students[index].lastName = lastName;
            students[index].name = name;
            students[index].surname = surname;
            students[index].birthDate = birthDate;
            students[index].address = address;
            students[index].phoneNumber = phoneNumber;
        }

        public void EditGroup(string groupName, string specialization, int courseNumber)
        {
            this.groupName = groupName;
            this.specialization = specialization;
            this.courseNumber = courseNumber;
        }

        public Student GetStudent(int index)
        {
            if (index < 0 && index >= students.Count)
            {
                throw new Exception("Індекс за межами");
            }
            return students[index];
        }
        public static void TransferStudents(Student student, Group sourceGroup, Group destinationGroup)
        {
            if (student is null || sourceGroup is null || destinationGroup is null)
            {
                throw new ArgumentNullException("Об'єкти не можуть бути null");
            }
            if (sourceGroup.RemoveStudent(student))
            {
                destinationGroup.AddStudent(student);
            }
        }

        private bool HasPassedStudent(Student student)
        {
            const int minPassingGrade = 60;

            return CheckGradeList(student.creditGrades, minPassingGrade) &&
                   CheckGradeList(student.courseWorkGrades, minPassingGrade) &&
                   CheckGradeList(student.examGrades, minPassingGrade);
        }
        private bool CheckGradeList(List<int> grades, int minGrade)
        {
            if (grades.Count == 0) return true;

            for (int i = 0; i < grades.Count; i++)
            {
                if (grades[i] < minGrade) return false;
            }
            return true;
        }
        public void ExpelFailedStudents()
        {
            for (int i = students.Count - 1; i >= 0; i--)
            {
                if (!HasPassedStudent(students[i]))
                {
                    students.RemoveAt(i);
                }
            }
            //students.RemoveAll(student => !HasPassedStudent(student));
        }
        private double CalculateAverageGrade(Student student)
        {
            //double totalGrades = student.creditGrades.Count + student.courseWorkGrades.Count + student.examGrades.Count;
            //return (student.creditGrades.Sum() + student.courseWorkGrades.Sum() + student.examGrades.Sum()) / totalGrades;
            var allGrades = student.creditGrades.Concat(student.courseWorkGrades).Concat(student.examGrades).ToList();

            return allGrades.Any() ? allGrades.Average() : 0;
        }
        public void ExpelWorstStudents()
        {
            int worstStudentIndex = 0;
            double worstAverageGrade = CalculateAverageGrade(students[0]);
            for (int i = 1; i < students.Count; i++)
            {
                double averageGrade = CalculateAverageGrade(students[i]);
                if (averageGrade > worstAverageGrade)
                {
                    worstAverageGrade = averageGrade;
                    worstStudentIndex = i;
                }
            }
            students.RemoveAt(worstStudentIndex);
        }
        public static bool operator ==(Group left, Group right)
        {
            if (ReferenceEquals(left, right)) return true;
            if (left is null || right is null) return false;
            return left.StudentCount == right.StudentCount;
        }

        public static bool operator !=(Group left, Group right) => !(left == right);

        public override bool Equals(object? obj)
        {
            if (obj is not Group group || group is null) return false;
            return this == (Group)obj;
        }
        public override int GetHashCode() => StudentCount.GetHashCode();
        public Student this[int index]
        {
            get
            {
                if (index < 0 || index >= students.Count)
                {
                    throw new IndexOutOfRangeException($"Індекс {index} виходить за межі діапазону [0, {students.Count - 1}]");
                }
                return students[index];
            }
            set
            {
                if (index < 0 || index >= students.Count)
                {
                    throw new IndexOutOfRangeException($"Індекс {index} виходить за межі діапазону [0, {students.Count - 1}]");
                }
                if (value is null)
                {
                    throw new ArgumentNullException("Студент не може бути null");
                }
                students[index] = value;
            }
        }

        //public int Count => students.Count;
        public IEnumerator<Student> GetEnumerator()
        {
            return new GroupEnumerator(students);
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        public class GroupEnumerator : IEnumerator<Student>
        {
            private readonly List<Student> students;
            private int currentIndex;

            public GroupEnumerator(List<Student> students)
            {
                this.students = students ?? throw new ArgumentNullException(nameof(students));
                currentIndex = -1; 
            }

            public Student Current
            {
                get
                {
                    if (currentIndex < 0 || currentIndex >= students.Count)
                        throw new InvalidOperationException("Енумератор не в поточному стані. Викличте MoveNext() перед читанням Current.");
                    return students[currentIndex];
                }
            }
            object IEnumerator.Current => Current;
            public bool MoveNext()
            {
                currentIndex++;
                return currentIndex < students.Count;
            }
            public void Reset()
            {
                currentIndex = -1;
            }

            public void Dispose()
            {
               
            }
        }
        public void SortByAverageGrade() => students.Sort(Student.ByAverageGradeComparer);
        public void SortByLastName() => students.Sort(Student.ByLastNameComparer);
        public void SortByAverageGradeDescending() => students.Sort(Student.ByAverageGradeDescendingComparer);

        public void Sort(IComparer<Student> comparer)
        {
            if (comparer is null) throw new ArgumentNullException(nameof(comparer));
            students.Sort(comparer);
        }
    }
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            
            Student student4 = new Student("Петренко", "Іван", "Олександрович", new BirthDate(15, 5, 2000));
            Student student5 = new Student("Коваленко", "Марія", "Сергіївна", new BirthDate(22, 8, 2001));
            Student student6 = new Student("Сидоренко", "Олена", "Миколаївна", new BirthDate(10, 12, 1999));
            Student student7 = new Student("Демченко", "Олександр", "Андрійович", new BirthDate(15, 5, 2000));
            Student student8 = new Student("Кравченко", "Олексій", "Сергійович", new BirthDate(22, 8, 2001));
            Student student9 = new Student("Пап", "Анна", "Тімофеївна", new BirthDate(10, 12, 1999));
            Student student10 = new Student("Великий", "Петро", "Григорійович", new BirthDate(15, 5, 2000));
            Student student11 = new Student("Хомутко", "Олеся", "Українівна", new BirthDate(22, 8, 2001));
            Student student12 = new Student("Самойлев", "Сергій", "Захарович", new BirthDate(10, 12, 1999));

            student4.addExamGrade(85);
            student4.addCreditGrade(90);
            student4.addCourseWorkGrade(90);

            student5.addExamGrade(45);
            student5.addCreditGrade(55);
            student5.addCourseWorkGrade(90);

            student6.addExamGrade(95);
            student6.addCreditGrade(88);
            student6.addCourseWorkGrade(90);

            student7.addExamGrade(89);
            student7.addCreditGrade(44);
            student7.addCourseWorkGrade(90);

            student8.addExamGrade(23);
            student8.addCreditGrade(87);
            student8.addCourseWorkGrade(90);

            student9.addExamGrade(45);
            student9.addCreditGrade(55);
            student9.addCourseWorkGrade(90);

            student10.addExamGrade(100);
            student10.addCreditGrade(58);
            student10.addCourseWorkGrade(90);

            student11.addExamGrade(45);
            student11.addCreditGrade(95);
            student11.addCourseWorkGrade(90);

            student12.addExamGrade(25);
            student12.addCreditGrade(40);
            student12.addCourseWorkGrade(90);

            Group group = new Group();
            group.EditGroup("ПІ-21-1", "Програмна інженерія", 2);

            group.AddStudent(student4);
            group.AddStudent(student5);
            group.AddStudent(student6);
            group.AddStudent(student7);
            group.AddStudent(student8);
            group.AddStudent(student9);
            group.AddStudent(student10);
            group.AddStudent(student11);
            group.AddStudent(student12);

            group.ShowAllStudents();
            Console.WriteLine("\n");
            Console.WriteLine("-------------------------------");

            Console.WriteLine("\n=== ТЕСТУВАННЯ ІТЕРАЦІЇ (foreach) ===");
            Console.WriteLine("Студенти групи:");
            int counter = 1;
            foreach (var student in group)
            {
                Console.WriteLine($"{counter++}. {student.FullName} - середній бал = {student.GetAverageGrade():F2}");
            }

            Console.WriteLine("\n=== СОРТУВАННЯ ЗА СЕРЕДНІМ БАЛОМ (СПАДАННЯ) ===");
            group.Sort(Student.ByAverageGradeComparer);
            group.ShowAllStudents();

            Console.WriteLine("\n=== СОРТУВАННЯ ЗА ПІБ (АЛФАВІТ) ===");
            group.Sort(Student.ByLastNameComparer);
            group.ShowAllStudents();

            Console.WriteLine("\n=== СОРТУВАННЯ ЗА СЕРЕДНІМ БАЛОМ (СПАДАННЯ) ===");
            group.Sort(Student.ByAverageGradeDescendingComparer);
            group.ShowAllStudents();
            

        }
    }
}


