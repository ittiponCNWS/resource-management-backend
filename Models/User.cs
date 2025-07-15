using System.ComponentModel.DataAnnotations;
public class User
{
    public int UserID { get; set; }
    [Required]
    public string UserName { get; set; }
    [Required]
    public string Password { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public string Gender { get; set; }
    public string PhoneNumber { get; set; }
    public string RegisterDate { get; set; }
    public int RoleID { get; set; }
    public Role UserRole { get; set; }

    public int StatusID { get; set; }
    public Status Status { get; set; }

}

public class Status
{
    public int StatusID { get; set; }
    public string StatusName { get; set; }
    public User User { get; set; } // บอกว่ามี 1 User ใช้สถานะนี้อยู่

}

