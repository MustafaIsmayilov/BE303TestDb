using BE303TestDbTask.Data.AppdbContext;
using BE303TestDbTask.Data.Entities;
using Microsoft.EntityFrameworkCore;

Console.WriteLine("Hello, World!");



AppDbContext _context = new();

Student s1 = new()
{
    Name = "Natiq",
    Surname = "Cinkacuq"
};

Student s2 = new()
{
    Name="Vali",
    Surname="Aliyev"
};

Student s3 = new()
{
    Name="Sahib",
    Surname="Verdiyev"
};

//_context.Students.Add(s1);


//Student? student = _context.Students.Find(1);
//student!.Name = "Gulbala";

//_context.Students.AddRange(s1,s2);

//_context.Add(s1);

//update
//Student student = _context.Students.Find(4)!;
//student.Surname = "Ahmedov";
//_context.Students.Update(student);

//var modifiedStudent = new Student
//{
//    Id = 2,
//    Name="Rafiq",
//    Surname="Ahmedov"
//};
//_context.Entry(modifiedStudent).State=EntityState.Modified;

//_context.Students.Where(s => s.Id > 2)
//    .ExecuteUpdate(x => x
//        .SetProperty(st => st.Surname,st=>null));

//delete

//Student student = _context.Students.Find(2)!;
//_context.Students.Remove(student);

//var deletedStudent = new Student
//{
//    Id = 2,
//    Name = "Rafiq",
//    Surname = "Ahmedov"
//};
//_context.Entry(deletedStudent).State =EntityState.Deleted;
//_context.Students.Where(s=>s.Surname==null)
//    .ExecuteDelete();

_context.SaveChanges();
