using static StudentService;

public class StudentService
{
    //In C#, a record is a special reference type (introduced in C# 9) 
    // designed primarily for storing immutable data with built-in value-based equality.
    // using a record saved us from writing 20+ lines of boilerplate class code just to 
    // hold student data.

    // Define a temp DTOs
    public record Student(int Id, string Name, string Department, int Age, double GPA);
    public record CourseEnrollment(int StudentId, string CourseName);

    public List<Student> GetStudents()
    {
        return
        [
            new(1, "Aarav",   "CS",   20, 8.9),
            new(2, "Priya",   "CS",   21, 9.4),
            new(3, "Rohan",   "ECE",  22, 7.2),
            new(4, "Ananya",  "MECH", 20, 8.1),
            new(5, "Vikram",  "CS",   23, 6.5),
            new(6, "Neha",    "ECE",  21, 8.9),
            new(7, "Kabir",   "MECH", 22, 7.8)
        ];
    }
    /// <summary>
    /// Query 8 - Safe Single Item Lookup - FirstOrDefault
    /// Goal: Find the first student in the "CIVIL" department without crashing if none exists.
    /// </summary>
    /// <returns>List of student</returns>
//    public Student? SafeSingleTimeRetrieval()
//    {
//        var students = GetStudents();

//        return students.FirstOrDefault(
//            s => s.Department == "CIVIL");
//    }
//    public Student? UniqueIdLookUp()
//{
//    var students = GetStudents();
//    return students.SingleOrDefault(s => s.Id == 2);
//}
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
    /// <summary>
    /// Query 11 - Basic Aggregations (Count, Average, Max, Min)
    /// </summary>
    /// <returns>Tuple values</returns>
    //public (int totalCsStudents, double averageGpa, double highestGpa)
    //    BasicAggregations()
    //{
    //    var students = GetStudents();

    //    int csCount = students.Count(s => s.Department == "CS");
    //    double avgGpa = students.Average(s => s.GPA);
    //    double highestGpa = students.Max(s => s.GPA);

    //    return (csCount, avgGpa, highestGpa);
    //}
    /// <summary>
    /// Query 12 - Remove Duplicates (Distinct / DistinctBy)
    /// Goal: List all unique departments offered.
    /// </summary>
    //public List<string> RemoveDuplicates()
    //{
    //    var students = GetStudents();

    //    return [.. students
    //    .Select(s => s.Department)
    //    .Distinct()];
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
    /// Query 13 - Grouping Data (GroupBy)
    /// Goal: Group students by department and calculate the average GPA per department.
    /// </summary>
    /// <returns></returns>
    public record StudentGroupingData(
    string Department,
    int TotalStudents,
    decimal AverageGPA
);

    public List<StudentGroupingData> GroupingData()
    {
        var students = GetStudents();

        return [.. students
        .GroupBy(s => s.Department)
        .Select(group => new StudentGroupingData(
            group.Key,
            group.Count(),
            Math.Round((decimal)group.Average(s => s.GPA), 2)
        ))];
    }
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
    // var csStudents = students.Where(s => s.Department == "CS");        
    //var csStudents = students.Where(s => s.Department == "CS" && s.GPA > 8.5);
    //var names = students.Select(s => s.Name);
    // var summaries = students.Select(s => new 
    // { 
    //     FullName = s.Name.ToUpper(), 
    //     IsHonors = s.GPA >= 8.5 
    // }).ToList();
    //return csStudents.ToList();
    // var sortedByDept = students.OrderBy(s => s.Department)
    //                            .ThenByDescending(s => s.GPA);

    //return new List<Student>();

}



//var list = new List<string>();

//var crash = list.FirstOrDefault();

