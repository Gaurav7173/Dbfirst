using System;
using System.Collections.Generic;

namespace DBfirst.Models
{
    public partial class Student
    {
        public long Id { get; set; }
        public string StudentName { get; set; } = null!;
        public long Age { get; set; }
        public string Gender { get; set; } = null!;
    }
}
