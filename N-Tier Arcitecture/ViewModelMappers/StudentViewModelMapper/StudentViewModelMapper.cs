using Business_Tier.DTOs.StudentDto;
using N_Tier_Arcitecture.Entities;

namespace N_Tier_Arcitecture.ViewModelMappers.StudentViewModelMapper
{ 
    public static class StudentViewModelMapper
    {
        public static StudentViewModel StudentViewModelMap(StudentDto studentDto)
        {
            return new StudentViewModel
            {
                StudentId = studentDto.StudentId,
                StudentName = studentDto.StudentName,
                Age = studentDto.Age,
                Standard = studentDto.Standard,
            };
        }
        public static List<StudentViewModel> StudentViewModelMap(List<StudentDto> studentDtos)
        {
            var students = new List<StudentViewModel>();
            foreach (var std in studentDtos)
            {
                students.Add
                (
                    new StudentViewModel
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
