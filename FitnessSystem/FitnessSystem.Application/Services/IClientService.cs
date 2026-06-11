using FitnessSystem.Application.DTOs;

namespace FitnessSystem.Application.Services;

/// <summary>
/// Интерфейс сервиса для работы с клиентами
/// </summary>
public interface IClientService
{
    Task<IEnumerable<ClientDto>> GetAllClientsAsync();
    Task<ClientDto?> GetClientByIdAsync(int id);
    Task<ClientDto?> GetClientByUserIdAsync(int userId);
    Task<int> GetTotalClientsCountAsync();
    Task<ClientDto> CreateClientAsync(CreateClientDto dto);
    Task<bool> UpdateClientAsync(int id, CreateClientDto dto);
    Task<bool> DeleteClientAsync(int id);
}








