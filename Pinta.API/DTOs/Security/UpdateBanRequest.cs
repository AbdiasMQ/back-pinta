namespace Pinta.API.DTOs.Security;

public class UpdateBanRequest
{
    public string reason { get; set; } = "";
    public DateTime? endDate { get; set; }
}