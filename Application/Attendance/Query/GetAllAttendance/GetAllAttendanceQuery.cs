using Domain.Entity.DTOS;
using MediatR;
using System;


namespace Application.Attendance.Query.GetAllAttendance
{
    public class GetAllAttendanceQuery : IRequest<IEnumerable<GetAllAttendanaceDto>>
    {
    }
}
