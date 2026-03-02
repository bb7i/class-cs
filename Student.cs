namespace App
{
    
    public class Student
    {
        public string firstName = "Nikita";
        private int age = 18;
        private int course = 1;
        private string group = "IS-1-23";
        public void SetAge(int V)
        {
            if(V > 10)
            {
            age = V; 
            }
        }
        public int GetAge()
        {
            return age;
        }
        public void GetCourse()
        {
            System.Console.WriteLine(course);
        }
        public void GetGroup()
        {
            System.Console.WriteLine(group);
        }
        public void SetCourse()
        {
            course++;
        }
    }
}