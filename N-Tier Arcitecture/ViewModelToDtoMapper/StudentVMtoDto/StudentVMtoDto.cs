using Business_Tier.DTOs.StudentDto;
using N_Tier_Arcitecture.Entities;

namespace N_Tier_Arcitecture.ViewModelToDtoMapper.StudentVMtoDto
{
    public static class StudentVMtoDto
    {
        public static StudentDto StudentViewModelMap(StudentViewModel studentmodel)
        {
            return new StudentDto
            {
                StudentId = studentmodel.StudentId,
                StudentName = studentmodel.StudentName,
                Age = studentmodel.Age,
                Standard = studentmodel.Standard,
            };
        }
        public static List<StudentDto> StudentViewModelMap(List<StudentViewModel> studentmodels)
        {
            var students = new List<StudentDto>();
            foreach (var std in studentmodels)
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
