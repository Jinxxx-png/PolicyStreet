using System;

namespace api.Models;

public class Employees
{
    public int Id { get; set; }
    public string Name { get; set; }

    public string Position { get; set; }

    public decimal Salary { get; set; }

    public DateTime HireDate { get; set; }

    public string Department { get; set; }
}
