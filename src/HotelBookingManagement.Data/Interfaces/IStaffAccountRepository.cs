using HotelBookingManagement.Models;
namespace HotelBookingManagement.Data.Interfaces;

public interface IStaffAccountRepository
{
    IReadOnlyList<StaffAccount> List(int actorId, int version);
    void Create(int actorId, int version, string username, string fullName, string role, string hash);
    void Update(int actorId, int version, int id, string username, string fullName, string role, bool active, StaffAccount? expected = null);
    void SetActive(int actorId, int version, int id, bool active);
    void ResetPassword(int actorId, int version, int id, string hash);
    void ChangePassword(int actorId, int version, string oldHash, string newHash);
}
