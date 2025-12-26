using Domain.Entity;
using Domain.Entity.DTOS;
using Domain.Interface;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repository
{
    public class AttendeeRepository : IAttendeeRepository
    {
        private readonly ApplicationDbContext _context;
        public AttendeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<AttendeeEntity?> CreateAttendeeAsync(CreateAttendanceDto createAttendanceDto)
        {
            var attendee = new AttendeeEntity
            {
                Title = createAttendanceDto.Title,
                Description = createAttendanceDto.Description,
                Category = createAttendanceDto.Category,
                IsCancelled = createAttendanceDto.IsCancelled
            };
            _context.Attendees.Add(attendee);
           await _context.SaveChangesAsync();

            return attendee;

        }

        public async  Task<bool> DeleteAttendeeAsync(string id)
        {
            var attendeeExist = await _context.Attendees.FirstOrDefaultAsync(a => a.Id == id);
            if (attendeeExist == null)
                return false;
            _context.Attendees.Remove(attendeeExist);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<GetAllAttendanaceDto>> GetAllAttendeesAsync()
        {
            var attendees = await _context.Attendees
                .Select(a => new GetAllAttendanaceDto
                {
                    Title = a.Title,
                    Date = a.Date,
                    Description = a.Description,
                    Category = a.Category,
                    IsCancelled = a.IsCancelled,
                    City = a.City,
                    Venue = a.Venue,
                    Latitude = a.Latitude,
                    Longitude = a.Longitude
                })
                .ToListAsync();

            return attendees;
        }

        public async Task<GetAllAttendanaceDto?> GetAttendeeByIdAsync(string id)
        {
            var attendeeEntity = await _context.Attendees
                .FirstOrDefaultAsync(x => x.Id == id);

            if (attendeeEntity == null)
                return null;

            var attendeeDto = new GetAllAttendanaceDto
            {
                Title = attendeeEntity.Title,
                Date = attendeeEntity.Date,
                Description = attendeeEntity.Description,
                Category = attendeeEntity.Category,
                IsCancelled = attendeeEntity.IsCancelled,
                City = attendeeEntity.City,
                Venue = attendeeEntity.Venue,
                Latitude = attendeeEntity.Latitude,
                Longitude = attendeeEntity.Longitude
            };

            return attendeeDto;
        }

        public async Task<bool> UpdateAttendeeAsync(string id, UpdateAttendanceDto updateAttendanceDto)
        {
            var attendeeExist= await _context.Attendees.FirstOrDefaultAsync(a => a.Id == id);
            if (attendeeExist == null)
                return false;
            attendeeExist.City = updateAttendanceDto.City;
            attendeeExist.Venue = updateAttendanceDto.Venue;
            attendeeExist.Latitude = updateAttendanceDto.Latitude;
            attendeeExist.Longitude = updateAttendanceDto.Longitude;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
