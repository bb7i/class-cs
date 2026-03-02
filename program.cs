using App;
namespace App
{
    class Programm
    {
        static void Main ()
        {
            Student Pasha = new Student();
            System.Console.WriteLine(Pasha.firstName);
            Pasha.firstName = "Pasha";
            System.Console.WriteLine(Pasha.firstName);
            System.Console.WriteLine(Pasha.GetAge());
            Pasha.SetAge(22);
            System.Console.WriteLine(Pasha.GetAge());
            Pasha.GetCourse();
            Pasha.SetCourse();
            Pasha.GetCourse();
            Pasha.GetGroup();
        }
    }
}