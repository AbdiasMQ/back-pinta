public class CreateUserRequest
{
    public string username { get; set; } ="";
    public string hashedPassword { get; set; } ="";
    public string email { get; set; } ="";
    public IFormFile? file { get; set; }
    public string confirmPassword { get; set; } ="";
    public bool acceptPrivacy { get; set; }
}