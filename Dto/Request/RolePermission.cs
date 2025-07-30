public class RolePermissionDto
{
    public string roleName { get; set; }
    public string roleDescription { get; set; }
    public List<PermissionDto> permissions { get; set; }
}

public class PermissionDto
{
    public int pageID { get; set; }
    public string pageName { get; set; }
    public bool view { get; set; }
    public bool create { get; set; }
    public bool edit { get; set; }
    public bool delete { get; set; }
    public bool export { get; set; }
}
