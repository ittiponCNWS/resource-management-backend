public class UserDto
{

    public int userID { get; set; }
    public string userName { get; set; }
    public string firstName { get; set; }
    public string lastName { get; set; }
    public DateOnly dateOfBirth { get; set; }
    public string gender { get; set; }
    public string phoneNumber { get; set; }
    public DateTime registerDate { get; set; }
    public int roleID { get; set; }
    public string roleName { get; set; }

    public int statusID { get; set; }
    public string statusName { get; set; }
}