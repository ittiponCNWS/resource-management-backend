public class UserCreateDto
{
    public string userName { get; set; }
    public string password { get; set; }
    public string firstName { get; set; }
    public string lastName { get; set; }
    public DateOnly dateOfBirth { get; set; }
    public string gender { get; set; }
    public string phoneNumber { get; set; }

    public int roleID { get; set; }
    public int statusID { get; set; }
}

public class UserUpdateRequest
{
    public int userID { get; set; }
    public string userName { get; set; }
    public string firstName { get; set; }
    public string lastName { get; set; }
    public DateOnly dateOfBirth { get; set; }
    public string gender { get; set; }
    public string phoneNumber { get; set; }
    public int roleID { get; set; }
    public Role userRole { get; set; }
    public int statusID { get; set; }
    public Status status { get; set; }

}

public class LoginDto
{
    public string userName { get; set; }
    public string password { get; set; }

}