using MediatR;
using OmniReserve.Domain.Entities;

namespace OmniReserve.Application.Rooms.Queries;

public record GetAllRoomsQuery() : IRequest<List<Room>>;