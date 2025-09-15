using Business_Tier.DTOs.StudentDto;
using DataAccess_Tier.Entitie;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Tier.Mappers
{
    public static class StudentMapper
    {
        public static StudentDto MapStudentDto(StudentEntity studentEntity)
        {
            return new StudentDto 
            {
                StudentId = studentEntity.StudentId,
                StudentName = studentEntity.StudentName,
                Age = studentEntity.Age,
                Standard = studentEntity.Standard,  
            };

        }
        public static List<StudentDto> MapStudentDto(List<StudentEntity> studentEntities)
        {
            var students = new List<StudentDto>();
            foreach (var std in studentEntities)
            {
                students.Add
                (
                    new StudentDto
                    {
                        StudentId = std.StudentId,
                        StudentName = std.StudentName,
                        Age = std.Age,
                        Standard = std.Standard,
                    }
                );
            }
            
            return students;
        }
    }
}
