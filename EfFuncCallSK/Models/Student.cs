namespace EfFuncCallSK.Models;

public class Student
{
    public int StudentId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? School { get; set; }
    public DateTime DateOfBirth { get; set; }

    public override string ToString()
    {
        return $"StudentID: {StudentId}, Name: {FirstName} {LastName}, School: {School}, DateOfBirth: {DateOfBirth.ToShortDateString()}";
    }
}
