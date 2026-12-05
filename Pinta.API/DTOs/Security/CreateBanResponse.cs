namespace Pinta.API.DTOs.Security;

public class CreateBanResponse
{
    public int id { get; set; }
    public int userId { get; set; }
    public string reason { get; set; } = "";
    public DateTime startDate { get; set; }
    public DateTime? endDate { get; set; }
}