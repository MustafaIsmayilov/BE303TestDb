using BE303TestDbTask.Data.AppdbContext;
using BE303TestDbTask.Data.Entities;

//class Program
//{
//    static void Main()
//    {
//        using var context = new AppDbContext();


//        if (!context.Students.Any())
//        {
//            var students = new List<Student>()
//            {
//                new Student{ FullName="Ali Aliyev", Age=19, Score=88.5, Group="BE303", IsActive=true },
//                new Student{ FullName="Aysel Mammadova", Age=20, Score=91, Group="BE303", IsActive=true },
//                new Student{ FullName="Murad Karimov", Age=18, Score=77, Group="BE302", IsActive=true },
//                new Student{ FullName="Nermin Huseynova", Age=21, Score=95, Group="BE301", IsActive=true },
//                new Student{ FullName="Kamal Hasanov", Age=22, Score=60, Group="BE302", IsActive=false },
//                new Student{ FullName="Lale Aliyeva", Age=19, Score=84, Group="BE303", IsActive=true },
//                new Student{ FullName="Ramil Qasimov", Age=20, Score=70, Group="BE301", IsActive=false },
//                new Student{ FullName="Gunel Abdullayeva", Age=23, Score=92, Group="BE303", IsActive=true },
//                new Student{ FullName="Elvin Mehdizade", Age=18, Score=68, Group="BE302", IsActive=true },
//                new Student{ FullName="Fidan Valiyeva", Age=21, Score=97, Group="BE301", IsActive=true },
//                new Student{ FullName="Tural Aliyev", Age=22, Score=55, Group="BE302", IsActive=false },
//                new Student{ FullName="Sabina Haciyeva", Age=20, Score=89, Group="BE303", IsActive=true },
//                new Student{ FullName="Farid Rasulov", Age=19, Score=73, Group="BE301", IsActive=true },
//                new Student{ FullName="Sevda Quliyeva", Age=21, Score=81, Group="BE302", IsActive=true },
//                new Student{ FullName="Rashad Ismayilov", Age=23, Score=65, Group="BE303", IsActive=false },
//            };

//            context.Students.AddRange(students);
//            context.SaveChanges();

//            Console.WriteLine("15 tələbə uğurla əlavə olundu!");
//        }
//        else
//        {
//            Console.WriteLine("Artıq tələbələr mövcuddur.");
//        }
//    }
//}

class Program
{
    static void Main()
    {
        using var context = new AppDbContext();

        ////filtering
        //var activeStudents = context.Students
        //    .Where(s => s.IsActive)
        //    .Select(s => new
        //    {
        //        s.FullName,
        //        s.Score
        //    })
        //    .ToList();

        //foreach (var s in activeStudents)
        //    Console.WriteLine($"{s.FullName} - {s.Score}");

        ////orderby
        //var orderedStudents = context.Students
        //    .OrderBy(s => s.Group)
        //    .ThenByDescending(s => s.Score)
        //    .ToList();

        //foreach (var s in orderedStudents)
        //    Console.WriteLine($"{s.Group} - {s.FullName} - {s.Score}");

        ////pagination
        //int pageNumber = 2;
        //int pageSize = 5;

        //var pagedStudents = context.Students
        //    .OrderBy(s => s.Group)
        //    .ThenByDescending(s => s.Score)
        //    .Skip((pageNumber - 1) * pageSize)
        //    .Take(pageSize)
        //    .ToList();

        //foreach (var s in pagedStudents)
        //    Console.WriteLine($"{s.FullName} - {s.Group} - {s.Score}");

        ////Single-result operations

        //var topStudent = context.Students
        //    .OrderByDescending(s => s.Score)
        //    .First();
        //Console.WriteLine($"Top Student: {topStudent.FullName} ({topStudent.Score})");

        //var singleGroupStudent = context.Students
        //    .SingleOrDefault(s => s.Group == "BE301");

        //Console.WriteLine(singleGroupStudent == null
        //    ? "BE301 group: none or more than one student"
        //    : $"Single BE301 Student: {singleGroupStudent.FullName}");

        //var studentById = context.Students
        //    .FirstOrDefault(s => s.Id == 1);

        //Console.WriteLine(studentById == null
        //    ? "Student with ID=1 not found"
        //    : $"ID=1 Student: {studentById.FullName}");

        ////Quantifier methods
        //bool hasScoreAbove90 = context.Students.Any(s => s.Score > 90);
        //bool allActiveAbove18 = context.Students
        //    .Where(s => s.IsActive)
        //    .All(s => s.Age > 18);
        //bool hasBE303 = context.Students
        //    .Select(s => s.Group)
        //    .Contains("BE303");
        //Console.WriteLine($"Any score > 90: {hasScoreAbove90}");
        //Console.WriteLine($"All active students > 18: {allActiveAbove18}");
        //Console.WriteLine($"Group BE303 exists: {hasBE303}");

        //Aggregate operations
        double averageScore = context.Students.Average(s => s.Score);
        double maxScore = context.Students.Max(s => s.Score);
        double minScore = context.Students.Min(s => s.Score);
        double totalScore = context.Students.Sum(s => s.Score);

        Console.WriteLine($"Average: {averageScore}");
        Console.WriteLine($"Max: {maxScore}");
        Console.WriteLine($"Min: {minScore}");
        Console.WriteLine($"Total: {totalScore}");
    }
}



