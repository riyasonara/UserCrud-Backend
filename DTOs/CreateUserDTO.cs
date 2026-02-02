namespace UserCrud.DTOs;

public class CreateUserDTO
{
    public string Name { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string Department { get; set; } = string.Empty;

    public string Designation { get; set; } = string.Empty;

    public decimal Salary { get; set; }
}
