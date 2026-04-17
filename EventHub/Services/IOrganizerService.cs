using EventHub.DTOs;

namespace EventHub.Services
{
    public interface IOrganizerService
    {
        // 🔹 Get all
        Task<IEnumerable<OrganizerDTO>> GetAllOrganizersAsync();

        // 🔹 Get by ID
        Task<OrganizerDTO?> GetOrganizerByIdAsync(int id);

        // 🔹 Create
        Task<OrganizerDTO> CreateOrganizerAsync(OrganizerCreateDTO dto);

        // 🔹 Update
        Task<OrganizerDTO?> UpdateOrganizerAsync(int id, OrganizerCreateDTO dto);

        // 🔹 Delete
        Task<bool> DeleteOrganizerAsync(int id);

        // 🔹 Count
        Task<int> GetOrganizerCountAsync();

        // 🔹 Queries (ALL should return DTOs)
        Task<IEnumerable<OrganizerDTO>> GetOrganizersWithUpcomingEventsAsync();

        Task<IEnumerable<OrganizerDTO>> GetOrganizersByEmailDomainAsync(string domain);

        Task<IEnumerable<OrganizerDTO>> GetOrganizersSortedByNameAsync();

        Task<Dictionary<string, int>> GetOrganizerCountByDepartmentAsync();

        Task<IEnumerable<OrganizerDTO>> GetOrganizersWithoutEventsAsync();

        Task<IEnumerable<OrganizerDTO>> GetOrganizersWithEventsAsync();

        Task<OrganizerDTO?> GetTopOrganizerAsync();

        Task<IEnumerable<OrganizerDTO>> GetOrganizersByEventLocationAsync(string location);

        Task<bool> DeleteOrganizerIfNoEventsAsync(int organizerId);
    }
}