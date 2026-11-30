using MediatR;

namespace OmniReserve.Application.Reservations.Commands.CreateReservation;
public class CreateReservationCommand : IRequest<Guid>
{
    public Guid RoomId { get; }
    public Guid UserId { get; }
    public DateTime StartDate { get; }
    public DateTime EndDate { get; }
    public decimal TotalPrice { get; }

    public CreateReservationCommand(
        Guid roomId,
        Guid userId,
        DateTime startDate,
        DateTime endDate,
        decimal totalPrice)
    {
        RoomId = roomId;
        UserId = userId;
        StartDate = startDate;
        EndDate = endDate;
        TotalPrice = totalPrice;
    }
  
}