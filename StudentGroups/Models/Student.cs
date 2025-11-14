namespace StudentGroups.Models
{
    public class Student
    {
        private static int _counter = 0;
        public int Id { get; }
        public string FullName { get; set; }
        public double Point { get; set; }
        public Student(string fullName, double point)
        {
            _counter++;
            Id = _counter;
            FullName = fullName;
            Point = point;
        }
        public void ShowInfo()
        {
            Console.WriteLine($"Id: {Id}, FullName: {FullName}, Point: {Point}");
        }
    }
}
