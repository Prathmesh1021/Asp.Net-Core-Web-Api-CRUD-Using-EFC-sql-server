using System;
using System.Collections.Generic;

namespace Asp.Net_Core_Web_Api_CRUD_Using_EFC___sql_server.Models;

public partial class Student
{
    public int Id { get; set; }

    public string? StudentName { get; set; }

    public string? StudentGender { get; set; }

    public int? Age { get; set; }

    public int? Standard { get; set; }

    public string? FatherName { get; set; }
}
