using Business_Tier.DTOs.StudentDto;
using Business_Tier.IServices;
using Business_Tier.Mappers;
using DataAccess_Tier.Entitie;
using DataAccess_Tier.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Business_Tier.Services
{
    public class StudentService : IStudentService
    {
        private readonly IGenericRepository<StudentEntity> _studentRepository;

        public StudentService(IGenericRepository<StudentEntity> studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<List<StudentDto>> GetAllAsync()
        {
            var students= await _studentRepository.GetAllAsync();

            return StudentMapper.MapStudentDto(students);
             
        }

        public async Task CreateAsync(StudentDto studentDto)
        {
            StudentEntity student = new StudentEntity
            {
                StudentId = new Guid(),
                StudentName = studentDto.StudentName,
                Standard = studentDto.Standard,
                Age = studentDto.Age,
            };

            await _studentRepository.InsertAsync(student);
            await _studentRepository.SaveAsync();
        }
        public async Task UpdateAsync(StudentDto studentDto)
        {
            StudentEntity student = new StudentEntity
            {
                StudentId = studentDto.StudentId,
                StudentName = studentDto.StudentName,
                Standard = studentDto.Standard,
                Age = studentDto.Age,
            };

             _studentRepository.UpdateAsync(student);
            await _studentRepository.SaveAsync();
        }
        public async Task DeleteAsync(Guid id)
        {
            await _studentRepository.DeleteAsync(id);
            await _studentRepository.SaveAsync();
        }
        public async Task<StudentDto> FindAsync(Guid id)
        {
            return StudentMapper.MapStudentDto
                (
                await _studentRepository.GetByIdAsync(id)
                );
        }
    }
}
