using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess_Tier.Entitie
{
    public class StudentEntity
    {
        [Key]
        public Guid StudentId { get; set; }
        public string? StudentName { get; set; }
        public int Age { get; set; }
        public int Standard { get; set; }
    }
}
