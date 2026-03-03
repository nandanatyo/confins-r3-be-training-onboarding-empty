using System.Threading.Tasks;

public interface IGuestTrObService
{
    Task<Guest> GetById(long guestId);
    Task<Guest> GetByIdNo(string idNo);
    Task<bool> HasActiveReservation(long guestId);
}