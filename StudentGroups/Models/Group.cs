namespace StudentGroups.Models
{
    public class Group
    {
        public int GroupNo { get; set; }
        public int StudentLimit { get; set; }
        public List<Student> Students { get; set; }
        public Group(int groupNo, int studentLimit)
        {
            GroupNo = groupNo;
            StudentLimit = studentLimit;
            Students = new List<Student>();
        }
        public void CheckGroupno()
        {
            Console.WriteLine("ilk ikisi boyuk herf qalan üçü kiçik herf");
            if (char.IsUpper(GroupNo.ToString()[0]) && char.IsDigit(GroupNo.ToString()[1]) && char.IsDigit(GroupNo.ToString()[2])&& char.IsDigit(GroupNo.ToString()[3]) && char.IsDigit(GroupNo.ToString()[4]))
            {
                Console.WriteLine("Group number is valid.");
            }
            else
            {
                Console.WriteLine("Group number is invalid.");
            }
        }
        public void AddStudent(Student student)
        {
            if (Students.Count < StudentLimit)
            {
                Students.Add(student);
                Console.WriteLine($"Telebe {student.FullName} elave olundu {GroupNo}.");
            }
            else
            {
                Console.WriteLine($"Telebeni elave etmek mümkün deyil {student.FullName}. Qrup {GroupNo} doludu.");
            }
        }
        public void GetStudent(Nullable<int> id)
        {
            foreach (var student in Students)
            {
                if (student.Id == id)
                {
                    student.ShowInfo();
                    return;
                }
            }
            Console.WriteLine($"Telebe tapilmadi Id: {id}");
        }
        public void GetAllStudents()
        {
            Console.WriteLine($"Qrup nomresi: {GroupNo}");
            foreach (var student in Students)
            {
                student.ShowInfo();
            }
        }
    }
}
