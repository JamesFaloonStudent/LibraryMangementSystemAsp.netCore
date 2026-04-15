namespace jf_assigment_1.Models;

public class Employee : AppUser
{
    public int EmployeeId { get; set; }

    public string Department { get; set; } = string.Empty;
}
