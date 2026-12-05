namespace Pinta.API.DTOs.Security;

public class CreateBanRequest
{
    public int userId { get; set; }
    public string reason { get; set; } = "";
}