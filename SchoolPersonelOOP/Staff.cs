using System;

public class Staff : SchoolMember
{
    public string Department { get; set; }

    public Staff(string name, int id, string department) : base(name, id)
    {
        Department = department;
    }

    public override void PerformRole()
    {
        Console.WriteLine($"{Name} is managing operations in the {Department} department.");
    }

    public override void DisplayProfile()
    {
        Console.WriteLine($"[STAFF] ID: {IdNumber} | Name: {Name} | Department: {Department}");
    }
}
