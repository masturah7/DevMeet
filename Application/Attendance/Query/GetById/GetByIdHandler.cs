using Domain.Entity.DTOS;
using Domain.Interface;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Attendance.Query.GetById
{
    public  class GetByIdHandler : IRequestHandler<GetByIdQuery, GetAllAttendanaceDto>
    {
        private readonly IAttendeeRepository _attendanceRepository;
        public GetByIdHandler(IAttendeeRepository attendanceRepository)
        {
            _attendanceRepository = attendanceRepository;
        }

        public async Task<GetAllAttendanaceDto> Handle(GetByIdQuery request, CancellationToken cancellationToken)
        {
            var attendance = await _attendanceRepository.GetAttendeeByIdAsync(request.Id);
            if (attendance == null)
                return null;

            var attendanceDto = new GetAllAttendanaceDto
            {
                Id = attendance.Id,
                Title = attendance.Title,
                Date = attendance.Date,
                Description = attendance.Description,
                Category = attendance.Category,
                IsCancelled = attendance.IsCancelled,
                City = attendance.City,
                Venue = attendance.Venue,
                Latitude = attendance.Latitude,
                Longitude = attendance.Longitude
            };
            return attendanceDto;

        }
    }
}
