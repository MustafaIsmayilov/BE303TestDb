namespace BE303TestDbTask.Data.Entities;

public class Student
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public int Age { get; set; }
    public double Score { get; set; }
    public bool IsActive { get; set; } = true;
    public string Group { get; set; }
}

