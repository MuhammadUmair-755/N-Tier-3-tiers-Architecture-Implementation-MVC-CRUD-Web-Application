using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Business_Tier.DTOs.StudentDto;

namespace Business_Tier.IServices
{
    public interface IStudentService
    {
        Task<List<StudentDto>> GetAllAsync();
        Task CreateAsync(StudentDto studentDto);
        Task UpdateAsync(StudentDto studentDto);
        Task DeleteAsync(Guid id);
        Task<StudentDto> FindAsync(Guid id);
    }
}
