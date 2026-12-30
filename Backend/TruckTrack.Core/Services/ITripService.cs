using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.DTOs.Public;
using TruckTrack.Core.DTOs.Trips;

namespace TruckTrack.Core.Services
{
    public interface ITripService
    {
        // Dispatcher / Admin
        Task<PagedResultDto<TripListDto>> GetTripsAsync(TripQueryDto query, CancellationToken ct = default);
        Task<TripResponseDto> GetTripByIdAsync(int id, CancellationToken ct = default);
        Task<TripResponseDto> CreateTripAsync(CreateTripDto dto, int? actorUserId = null, CancellationToken ct = default);
        Task<TripResponseDto> UpdateTripAsync(int id, UpdateTripDto dto, CancellationToken ct = default);
        Task<TripResponseDto> AssignTripAsync(int id, AssignTripDto dto, int? actorUserId = null, CancellationToken ct = default);
        Task<TripResponseDto> DispatchTripAsync(int id, CancellationToken ct = default);
        Task<TripResponseDto> CompleteTripAsync(int id, CancellationToken ct = default);
        Task<TripResponseDto> CancelTripAsync(int id, CancelTripDto dto, int? actorUserId = null,  CancellationToken ct = default);

        // Driver (driverId comes from the JWT, never from the request body)
        Task<PagedResultDto<TripListDto>> GetMyTripsAsync(int driverId, TripQueryDto query, CancellationToken ct = default);
        Task<TripResponseDto> GetMyTripByIdAsync(int id, int driverId, CancellationToken ct = default);
        Task<TripResponseDto> StartTripAsync(int id, int driverId, CancellationToken ct = default);

        // Public tracking link
        Task<PublicTripTrackingDto> GetPublicTrackingAsync(string token, CancellationToken ct = default);
    }
}
