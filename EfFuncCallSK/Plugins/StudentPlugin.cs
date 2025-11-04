using System.ComponentModel;
using System.Text.Json;
using EfFuncCallSK.Models;
using Microsoft.SemanticKernel;

namespace EfFuncCallSK.Plugins;

public class StudentPlugin {
  [KernelFunction, Description("Get student details by first name and last name")]
  public static string? GetStudentDetails(
	  [Description("student first name, e.g. Kim")]
	  string firstName,
	  [Description("student last name, e.g. Ash")]
	  string lastName
  ) {
    var db = Utils.GetDbContext();
    var studentDetails = db.Students
      .Where(s => s.FirstName == firstName && s.LastName == lastName).FirstOrDefault();
    if (studentDetails == null)
      return null;
    return studentDetails.ToString();
  }

  [KernelFunction, Description("Get students in a school given the school name")]
  public static string? GetStudentsBySchool(
    [Description("The school name, e.g. Nursing")]
    string school
  ) {
    var studentsBySchool = Utils.GetDbContext().Students
      .Where(s => s.School == school).ToList();
    if (studentsBySchool.Count == 0)
      return null;
    return JsonSerializer.Serialize(studentsBySchool);
  }


  [KernelFunction, Description("Get the school with most or least students. Takes boolean argument with true for most and false for least.")]
  static public string? GetSchoolWithMostOrLeastStudents(
    [Description("isMost is a boolean argument with true for most and false for least. Default is true.")]
    bool isMost = true
  ) {
    var students = Utils.GetDbContext().Students.ToList();
    IGrouping<string, Student>? schoolGroup = null;
    if (isMost)
      schoolGroup = students.GroupBy(s => s.School)
          .OrderByDescending(g => g.Count()).FirstOrDefault()!;
    else
        schoolGroup = students.GroupBy(s => s.School)
            .OrderBy(g => g.Count()).FirstOrDefault()!;
    if (schoolGroup != null)
      return $"{schoolGroup.Key} has {schoolGroup.Count()} students";
    else
      return null;
  }

    [KernelFunction, Description("Get students grouped by school.")]
    static public string? GetStudentsInSchool()
    {
        var students = Utils.GetDbContext().Students.ToList().GroupBy(s => s.School)
          .OrderByDescending(g => g.Count());
        if (students == null)
            return null;
        else
            return JsonSerializer.Serialize(students);
    }
  
  private static int GetAge(DateTime dob) {
    var today = DateTime.Today;
    int age = today.Year - dob.Year;
    if (dob.Date > today.AddYears(-age)) age--;
    return age;
  }

[KernelFunction, Description("Get students older than the specified age.")]
public static string? GetStudentsOlderThan(
  [Description("Age threshold, e.g. 20")] int age
) {
  var today = DateTime.Today;
  // If someone is older than 'age' (i.e. age > ageThreshold),
  // they were born on or before the date (today minus (age+1) years).
  var cutoff = today.AddYears(-(age + 1));

  var db = Utils.GetDbContext();
  // Compare DateOfBirth to the cutoff. This expression can be translated to SQL.
  var result = db.Students
    .Where(s => s.DateOfBirth <= cutoff)
    .ToList();

  return result.Count == 0 ? null : JsonSerializer.Serialize(result);
}

[KernelFunction, Description("Get students NOT older than the specified age.")]
public static string? GetStudentsNotOlderThan(
  [Description("Age threshold, e.g. 20")] int age
) {
  var today = DateTime.Today;
  var cutoff = today.AddYears(-(age + 1));

  var db = Utils.GetDbContext();
  // NOT older than 'age' means DateOfBirth is after the cutoff (younger or exactly age).
  var result = db.Students
    .Where(s => s.DateOfBirth > cutoff)
    .ToList();

  return result.Count == 0 ? null : JsonSerializer.Serialize(result);
}


  [KernelFunction, Description("Get students who will celebrate their birthdays within the next specified number of months.")]
    public static string? GetStudentsWithUpcomingBirthdays(
    [Description("Number of months ahead to check, e.g. 2")] int monthsAhead = 2
    ) {
    var today = DateTime.Today;
    var futureDate = today.AddMonths(monthsAhead);
    var db = Utils.GetDbContext();

    // Materialize first (run SQL, then do logic in memory)
    var result = db.Students
        .AsEnumerable()
        .Where(s => {
        var nextBirthday = new DateTime(today.Year, s.DateOfBirth.Month, s.DateOfBirth.Day);
        if (nextBirthday < today)
            nextBirthday = nextBirthday.AddYears(1);
        return nextBirthday <= futureDate;
        })
        .ToList();

    return result.Count == 0 ? null : JsonSerializer.Serialize(result);
    }


  [KernelFunction, Description("Get students born in the specified month.")]
    public static string? GetStudentsBornInMonth(
    [Description("Month number (1 = January, 2 = February, etc.)")] int month
    )
    {
        if (month < 1 || month > 12)
            return null;

        var db = Utils.GetDbContext();
        var result = db.Students
            .AsEnumerable() // ensures it runs even if EF translation fails
            .Where(s => s.DateOfBirth.Month == month)
            .ToList();

        return result.Count == 0 ? null : JsonSerializer.Serialize(result);
    }
}
