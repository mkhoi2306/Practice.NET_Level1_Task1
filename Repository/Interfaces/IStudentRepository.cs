using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task1.Data.Models;

namespace Task1.Data.Interfaces
{
    public interface IStudentRepository
    {
        Task<IEnumerable<Student>> GetAllAsync();
        Task<Student?> GetByIdAsync(int id);
        Task AddAsync(Student student);
        Task<bool> ExistsAsync(int id);
        Task UpdateAsync(Student student);
        Task DeleteAsync(Student student);
        Task SaveChangesAsync();
    }
}
