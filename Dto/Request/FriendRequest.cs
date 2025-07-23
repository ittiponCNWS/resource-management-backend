public class DeleteIdListRequest
{
    public List<int> idList { get; set; }
}

public class UpdatePasswordRequest
{
    public int userID { get; set; }
    public string newPassword { get; set; }
}