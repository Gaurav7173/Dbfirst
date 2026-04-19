using System;
using System.Collections.Generic;

namespace DBfirst.Models
{
    public partial class Employee
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public long? Salary { get; set; }
    }
}
