using System;
using System.Collections.Generic;

namespace Asp.Net_Core_Web_Api_CRUD_Using_EFC___sql_server.Models;

public partial class EmployeeDetail
{
    public int Id { get; set; }

    public string Address { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public string Email { get; set; } = null!;

    public int EmployeeId { get; set; }

    public virtual Employee Employee { get; set; } = null!;
}
