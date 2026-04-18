using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    [HttpPost]
    public IActionResult Create([FromForm] UserDto user)
    {
        var birth = DateTime.Parse(user.BirthDate);
        var age = DateTime.Today.Year - birth.Year;
        bool isM = user.Gender.ToLower().StartsWith("м");
        
        string label = age < 18 ? (isM ? "Мальчик" : "Девочка") : (isM ? "Мужчина" : "Женщина");

        return Ok(new { status = "Success", type = label });
    }
}
