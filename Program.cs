List<Student> students = new List<Student>
{
    new Student { Id = 1, Name = "Alice", DateOfBirth = new DateTime(2000, 5, 15) },
    new Student { Id = 2, Name = "Bob", DateOfBirth = new DateTime(1999, 8, 25) },
    new Student { Id = 3, Name = "Charlie", DateOfBirth = new DateTime(2001, 3, 10) }
};


List<Course> courses = new List<Course>
{
    new Course { Id = 101, Title = "Mathematics", Credits = 4 },
    new Course { Id = 102, Title = "Computer Science", Credits = 3 },
    new Course { Id = 103, Title = "Physics", Credits = 4 }
};


List<Enrollment> enrollments = new List<Enrollment>
{
    new Enrollment { Id = 1, StudentId = 1, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 15) },
    new Enrollment { Id = 2, StudentId = 1, CourseId = 102, EnrollmentDate = new DateTime(2023, 1, 20) },
    new Enrollment { Id = 3, StudentId = 2, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 18) },
    new Enrollment { Id = 4, StudentId = 3, CourseId = 103, EnrollmentDate = new DateTime(2023, 1, 22) },
    new Enrollment { Id = 5, StudentId = 3, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 25) },
    new Enrollment { Id = 6, StudentId = 3, CourseId = 102, EnrollmentDate = new DateTime(2023, 1, 30) }
};

//1
var math = enrollments.Join(courses,
    e => e.CourseId,
    c => c.Id,
    (e,c) => new
    {
        e.StudentId
    }).Join(students,
    s => s.StudentId,
    m => m.Id,
    (s,m) => new
    {
        m.Name
    }).Distinct();
/*foreach (var s in math)
{
    Console.WriteLine(s);
}*/

//2
var charlie = enrollments.Join(courses,
    e => e.CourseId,
    c => c.Id,
    (e,c) => new
    {
        e.StudentId,
        c.Title
    }).Join(students,
    s => s.StudentId,
    m => m.Id,
    (s,m) => new
    {
        m.Name,
        s.Title
    }).Where(arg => arg.Name == "Charlie");

/*foreach (var s in charlie)
{
    Console.WriteLine(s.Name + ":" + s.Title);
}*/

//3
var multiple = students
    .SelectMany(student => enrollments.Where(e => e.StudentId == student.Id),
        ((student, enrollment) => new
        {
            student.Name,
            num = enrollments.Count(e => e.StudentId == student.Id)
        })).Distinct().Where(arg => arg.num > 1);

/*foreach (var e in multiple)
{
    Console.WriteLine(e.Name + ":" + e.num);
}*/

//4
var today = DateTime.Today;

var ageGroups = enrollments
    .Join(students,
        e => e.StudentId,
        s => s.Id,
        (e, s) => new
        {
            Enrollment = e,
            Student = s,
            Age = today.Year - s.DateOfBirth.Year
        })
    .Join(courses,
        es => es.Enrollment.CourseId,
        c => c.Id,
        (es, c) => new
        {
            es.Student,
            es.Age,
            CourseTitle = c.Title
        })
    .GroupBy(x => new
    {
        AgeRange = x.Age < 20 ? "Младше 20"
            : x.Age < 30 ? "20-29"
            : x.Age < 40 ? "30-39"
            : "40+",
        x.CourseTitle
    })
    .Select(g => new
    {
        g.Key.AgeRange,
        g.Key.CourseTitle,
        AvgAge = g.Average(x => x.Age)
    });

/*foreach (var a in ageGroups)
{
    Console.WriteLine(a.AgeRange + " - " + a.CourseTitle + " - " + a.AvgAge);
}*/

//5
var filtered = enrollments.Join(students,
    e => e.StudentId,
    s => s.Id,
    (e, s) => new
    {
        s.Name,
        e.CourseId,
        e.EnrollmentDate
    }).Join(courses,
    f => f.CourseId,
    c => c.Id,
    ((arg1, course) => new
    {
        arg1.Name,
        arg1.EnrollmentDate,
        course.Title,
        course.Credits
    })).Where(arg => arg.Credits == 4 && arg.EnrollmentDate == new DateTime(2023, 1, 15));

/*foreach (var f in filtered)
{
    Console.WriteLine(f.Name + " " + f.Title + " " + f.EnrollmentDate + " " + f.Credits);
}*/

//6
var credits = enrollments.Join(students,
    e => e.StudentId,
    s => s.Id,
    (e, s) => new
    {
        s.Name,
        e.CourseId,
    }).Join(courses,
    f => f.CourseId,
    c => c.Id,
    ((arg1, course) => new
    {
        arg1.Name,
        course.Title,
        course.Credits
    }));

var creditsCounted = credits
    .GroupBy(arg => arg.Name)
    .Select(grouping => new
    {
        name = grouping.Key,
        sum = grouping.Sum(arg => arg.Credits)
    });

/*foreach (var c in creditsCounted)
{
    Console.WriteLine(c.name + ":" + c.sum);
}*/

//7
var numOfStudents = enrollments
    .GroupBy(enrollment => enrollment.CourseId)
    .Select(grouping => new
    {
        CourseId = grouping.Key,
        StudentsCounter = grouping.Count()
    });

/*foreach (var n in numOfStudents)
{
    Console.WriteLine(n.CourseId + ":" + n.StudentsCounter);
}*/

//8
var bobEnrolled = enrollments.Join(students,
    e => e.StudentId,
    s => s.Id,
    (e, s) => new
    {
        e,
        s.Name
    }).Where(arg => arg.Name == "Bob")
    .Select(arg => arg.e);

var bobNotEnrolled = enrollments
    .ExceptBy(bobEnrolled.Select(e => e.CourseId), e => e.CourseId)
    .Distinct();

foreach (var e in bobNotEnrolled)
{
    Console.WriteLine(e.CourseId);
}





