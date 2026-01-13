using Application.Attendance.Query.GetAllAttendance;
using Application.Attendance.Query.GetById;
using Domain.Entity.DTOS;
using Domain.Interface;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendeeRepository _attendeeRepository;
        private readonly IMediator _mediator;
        public AttendanceController(IAttendeeRepository attendeeRepository, IMediator mediator)
        {
            _attendeeRepository = attendeeRepository;
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAttendees()
        {
            var attendees = await _mediator.Send(new GetAllAttendanceQuery());
            return Ok(attendees);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAttendeeById(string id)
        {
            var attendee = await _mediator.Send(new GetByIdQuery(id));
            if (attendee == null)
                return NotFound();
            return Ok(attendee);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAttendee([FromBody] CreateAttendanceDto createAttendanceDto)
        {
            var attendee = await _attendeeRepository.CreateAttendeeAsync(createAttendanceDto);
            return CreatedAtAction(nameof(GetAttendeeById), new { id = attendee.Id }, attendee);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAttendee([FromRoute] string id, [FromBody] UpdateAttendanceDto updateAttendanceDto)
        {
            var result = await _attendeeRepository.UpdateAttendeeAsync(id, updateAttendanceDto);
            if (!result)
                return NotFound();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAttendee([FromRoute] string id)
        {
            var result = await _attendeeRepository.DeleteAttendeeAsync(id);
            if (!result)
                return NotFound();
            return NoContent();
        }

    }
}
