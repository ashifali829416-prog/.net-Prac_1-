using System;

class Student
{
// Private Data Members (Access Modifiers) private int studentId;
private string studentName; private string course;
// Constructor
public Student(int id, string name, string courseName)
{
studentId = id; studentName = name; course = courseName;
}
// Public Method
public void DisplayDetails()
{
Console.WriteLine("===== Student Admission Details =====");
Console.WriteLine("Student ID : " + studentId); Console.WriteLine("Student Name : " +
studentName);
Console.WriteLine("Course	: " + course);
}
}

class Program
{
static void Main(string[] args)
{
// Object Creation
Student s1 = new Student(3485, Md Ashik", "CE");
// Calling Method s1.DisplayDetails();
Console.ReadKey();
}
 
}	 
