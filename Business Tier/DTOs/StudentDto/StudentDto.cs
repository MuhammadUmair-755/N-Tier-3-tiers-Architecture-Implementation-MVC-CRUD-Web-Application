using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Tier.DTOs.StudentDto
{
    public class StudentDto
    {
        public Guid StudentId { get; set; }
        public string? StudentName { get; set; }
        public int Age { get; set; }
        public int Standard { get; set; }
    }
}
