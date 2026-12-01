using OmniReserve.Domain.Entities;

namespace OmniReserve.Application.Interfaces; 

public interface IRoomRepository
{
    public Task AddAsync (Room room); 

    public Task<Room?> GetByIdAsync (Guid Id);
    public Task <Room?> SearchByNumberAsync (string roomNumber); //
    public Task <List<Room>> GetRoomByTypeRawAsync (string roomType);
    public Task<List<Room>> GetAllAsync(CancellationToken cancellationToken = default);
}