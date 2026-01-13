using Domain.Entity.DTOS;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Attendance.Query.GetById
{
    public class GetByIdQuery : IRequest<GetAllAttendanaceDto>
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public GetByIdQuery(string id)

        {
            Id = id;
        }
    }
}
