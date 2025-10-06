using System;
using System.Collections.Generic;

namespace Asp.Net_Core_Web_Api_CRUD_Using_EFC___sql_server.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public long Salary { get; set; }

    public int ManagerId { get; set; }

    public virtual EmployeeDetail? EmployeeDetail { get; set; }

    public virtual Managesr Manager { get; set; } = null!;
}
