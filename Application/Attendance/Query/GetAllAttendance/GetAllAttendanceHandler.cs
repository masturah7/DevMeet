using Domain.Entity.DTOS;
using Domain.Interface;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Attendance.Query.GetAllAttendance
{
    public class GetAllAttendanceHandler : IRequestHandler<GetAllAttendanceQuery, IEnumerable<GetAllAttendanaceDto>>
    {
        private readonly IAttendeeRepository _attendanceRepository;
        public GetAllAttendanceHandler(IAttendeeRepository attendanceRepository)
        {
            _attendanceRepository = attendanceRepository;
        }

        public async Task<IEnumerable<GetAllAttendanaceDto>> Handle(GetAllAttendanceQuery request, CancellationToken cancellationToken)
        {
            var attendances = await _attendanceRepository.GetAllAttendeesAsync();
            var attendanceDtos = attendances.Select(a => new GetAllAttendanaceDto
            {
                Id = a.Id,
                Title = a.Title,
                Date = a.Date,
                Description = a.Description,
                Category = a.Category,
                IsCancelled = a.IsCancelled,
                City = a.City,
                Venue = a.Venue,
                Latitude = a.Latitude,
                Longitude = a.Longitude
            });
            
            return attendanceDtos;
        }
    }
}
