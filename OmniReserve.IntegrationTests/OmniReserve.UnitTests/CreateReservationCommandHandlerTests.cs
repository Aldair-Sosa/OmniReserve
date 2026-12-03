using NSubstitute;
using Xunit;
using OmniReserve.Application.Interfaces;
using OmniReserve.Application.Reservations.Commands.CreateReservation;
using OmniReserve.Domain.Entities;

namespace OmniReserve.UnitTests;

public class CreateReservationCommandHandlerTests
{
    // Se agrego un test unitario para verificar que el manejador de comandos de creación de reservas funciona correctamente, asegurando que se genera un nuevo ID de reserva y que la reserva se guarda en el repositorio.
    [Fact]
    public async Task Handle_WhenValidCommand_ReturnsNewReservationIdAndSaves()
    {
        
        var reservationRepoMock = Substitute.For<IReservationRepository>();

        
        var command = new CreateReservationCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(3),
            500.00m     
        );

        reservationRepoMock
            .IsRoomAvailableAsync(command.RoomId, command.StartDate, command.EndDate)
            .Returns(true);

        var handler = new CreateReservationCommandHandler(reservationRepoMock);

        var resultId = await handler.Handle(command, CancellationToken.None);

    
        Assert.NotEqual(Guid.Empty, resultId);

        await reservationRepoMock.Received(1).AddAsync(Arg.Any<Reservation>());
    }

// Se agrego un test unitario para verificar que el manejador de comandos de creación de reservas lanza una excepción cuando la habitación no está disponible, asegurando que no se guarda ninguna reserva en el repositorio.
    [Fact]
public async Task Handle_WhenRoomIsNotAvailable_ThrowsException()
{
    
    var reservationRepoMock = Substitute.For<IReservationRepository>();

    var command = new CreateReservationCommand(
        Guid.NewGuid(),
        Guid.NewGuid(),
        DateTime.UtcNow.AddDays(1),
        DateTime.UtcNow.AddDays(3),
        500.00m     
    );

    reservationRepoMock
        .IsRoomAvailableAsync(command.RoomId, command.StartDate, command.EndDate)
        .Returns(false);

    var handler = new CreateReservationCommandHandler(reservationRepoMock);

   
    Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

    await Assert.ThrowsAsync<Exception>(act);

    await reservationRepoMock.DidNotReceive().AddAsync(Arg.Any<Reservation>());
}

}