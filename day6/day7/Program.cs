//using System;
//using System.Collections.Generic;
//using System.Linq;

//var studentService = new StudentService();


// Run InnerJoin
//var studentCourses = studentService.InnerJoin();
//foreach (var item in studentCourses)
//{
//    Console.WriteLine($"Student: {item.StudentName}, Course: {item.CourseName}");
//}

//public class StudentService
//{
    //In C#, a record is a special reference type (introduced in C# 9) 
    // designed primarily for storing immutable data with built-in value-based equality.
    // using a record saved us from writing 20+ lines of boilerplate class code just to 
    // hold student data.

    // Define temp DTOs
    //public record Student(int Id, string Name, string Department, int Age, double GPA);
    //public record CourseEnrollment(int StudentId, string CourseName);
    //public record StudentGroupingData(string Department, int StudentCount, decimal AverageGPA);
    //public record StudentCourse(string StudentName, string CourseName);

    //public List<Student> GetStudents()
    //{
    //    return
    //    [
    //        new(1, "Aarav",   "CS",   20, 8.9),
    //        new(2, "Priya",   "CS",   21, 9.4),
    //        new(3, "Rohan",   "ECE",  22, 7.2),
    //        new(4, "Ananya",  "MECH", 20, 8.1),
    //        new(5, "Vikram",  "CS",   23, 6.5),
    //        new(6, "Neha",    "ECE",  21, 8.9),
    //        new(7, "Kabir",   "MECH", 22, 7.8)
    //    ];
    //}

    /// <summary>
    /// Query 12 - Grouping (GroupBy)
    /// Goal: Group students by department, count them, and compute rounded average GPA.
    /// </summary>
    /// <returns>List of StudentGroupingData</returns>
    //public List<StudentGroupingData> GroupingData()
    //{
    //    var students = GetStudents();
    //    return [.. students.GroupBy(s => s.Department)
    //                       .Select(group => new StudentGroupingData(
    //                            group.Key,
    //                            group.Count(),
    //                            Math.Round(group.Average(s => (decimal)s.GPA), 2)
    //                       ))];
    //}

    /// <summary>
    /// Query 8 - Safe Single Item Lookup - FirstOrDefault
    /// Goal: Find the first student in the "CIVIL" department without crashing if none exists.
    /// </summary>
    /// <returns>List of student</returns>
    //public Student? SafeSingleTimeRetrival()
    //{
    //    // Returns null instead of throwing InvalidOperationException (unlike .First())
    //    return students.FirstOrDefault<Student>(
    //        s => s.Department == "CIVIL");
    //}
    //public Student? UniqueIdLookUp()
    //{
    //    return students.SingleOrDefault(s => s.Id == 2);
    //}

    /// <summary>
    /// Query 10 - Checking Conditions (Any and All)
    /// Goal: Check if any student failed (GPA < 7.0) and whether all students are adults.
    /// </summary>
    /// <returns>Tuple values</returns>
    //public (bool hasLowGpa, bool isAllAreAdults) CheckingConditions()
    //{
    //    var students = GetStudents();
    //    bool hasLowGpa = students.Any(s => s.GPA < 7.0);        // true
    //    bool isAllAreAdults = students.All(s => s.Age >= 18);   // true

    //    return (hasLowGpa, isAllAreAdults);
    //}

    //public (int totalCsStudents, double averageGPA, double highestGPA) GetStudentAggregates()
    //{
    //    var students = GetStudents();

    //    int csCount = students.Count(s => s.Department == "CS");
    //    double averageGPA = students.Average(s => s.GPA);
    //    double highestGPA = students.Max(s => s.GPA);

    //    return (csCount, averageGPA, highestGPA);
    //}

    //public List<CourseEnrollment> GetCourseEnrollments()
    //{
    //    return new List<CourseEnrollment>
    //    {
    //        new(1, "Data Structures"),
    //        new(1, "Operating Systems"),
    //        new(2, "AI & ML"),
    //        new(3, "Digital Circuits"),
    //        new(6, "Embedded Systems")
    //    };
    //}

    /// <summary>
    /// test summary
    /// </summary>
    /// <returns></returns>
    //public List<Student> Pagination()
    //{
    //    var students = GetStudents();
    //    return [.. students
    //        .OrderByDescending(s => s.GPA)
    //        .Skip(1)
    //        .Take(2)];
    //}

    //public List<Student> FilterData()
    //{
    //    var students = GetStudents();
    //    var csStudents = students.Where(s => s.Department == "CS");        
    //    var csStudents = students.Where(s => s.Department == "CS" && s.GPA > 8.5);
    //    var names = students.Select(s => s.Name);
    //    var summaries = students.Select(s => new 
    //    { 
    //        FullName = s.Name.ToUpper(), 
    //        IsHonors = s.GPA >= 8.5 
    //    }).ToList();
    //    return csStudents.ToList();
    //    var sortedByDept = students.OrderBy(s => s.Department)
    //                               .ThenByDescending(s => s.GPA);
    //    return new List<Student>();
    //}

    /// <summary>
    /// Query 13 - Inner Join
    /// Goal: Match students with their enrolled courses by StudentId.
    /// </summary>
    /// <returns>List of StudentCourse</returns>
    //public List<StudentCourse> InnerJoin()
    //{
    //    var students = GetStudents();
    //    var enrollments = GetCourseEnrollments();

    //    return [.. students.Join(
    //            enrollments,
    //            student => student.Id,
    //            enrollment => enrollment.StudentId,
    //            (student, enrollment) => new StudentCourse(student.Name, enrollment.CourseName))];
    //}
    //public List<StudentCourse> LeftJoin()
    //{
    //    var students = GetStudents();
    //    var enrollments = GetCourseEnrollments();

    //    return [.. students.GroupJoin(
    //            enrollments,
    //            student => student.Id,
    //            enrollment => enrollment.StudentId,
    //            (student, studentEnrollments) => new { student, studentEnrollments })
    //        .SelectMany(
    //            x => x.studentEnrollments.DefaultIfEmpty(),
    //            (x, enrollment) => new StudentCourse(
    //                x.student.Name,
    //                enrollment?.CourseName ?? "Not Enrolled"))];
    //}
    /// <summary>
	/// Query 15 - Flattening Nested Collections (SelectMany)
	/// </summary>
	/// <returns>List of unique string</returns>
	//public List<string> FlattingNestedCollections()
 //   {
 //       var studentSkills = new List<(string Name, List<string> Skills)>
 //       {
 //           ("Aarav", new() { "C#", "SQL" }),
 //           ("Priya", new() { "Python", "C#", "Docker" })
 //       };

        // Flattens List<List<string>> into IEnumerable<string> -> ["C#", "SQL", "Python", "Docker"]
//        return [.. studentSkills.SelectMany(s => s.Skills).Distinct()];
//    }
//}