using Domain.Entity;
using Domain.Entity.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface IAttendeeRepository
    {
        Task <List<AttendeeEntity>> GetAllAttendeesAsync();
        Task <AttendeeEntity?> GetAttendeeByIdAsync(string id);

        Task <AttendeeEntity?> CreateAttendeeAsync(CreateAttendanceDto createAttendanceDto);

        Task <bool> UpdateAttendeeAsync(string id,UpdateAttendanceDto updateAttendanceDto);
        Task <bool> DeleteAttendeeAsync(string id);
    }
}
