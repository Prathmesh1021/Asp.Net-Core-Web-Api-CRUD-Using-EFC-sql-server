using System;
using System.Collections.Generic;

namespace Asp.Net_Core_Web_Api_CRUD_Using_EFC___sql_server.Models;

public partial class Managesr
{
    public int ManagerId { get; set; }

    public string ManagerFirstName { get; set; } = null!;

    public string ManagerLastName { get; set; } = null!;

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
