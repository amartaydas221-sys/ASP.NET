using System;
using System.Collections.Generic;

namespace SQLCONNECTION.Data.Entities;

public partial class Department
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
}
