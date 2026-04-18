public class UserDto
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public string Phone { get; set; } = "";
    public string BirthDate { get; set; } = "";
    public string Gender { get; set; } = "";
    public string Username { get; set; } = "";
    public IFormFile? Image { get; set; }
}
