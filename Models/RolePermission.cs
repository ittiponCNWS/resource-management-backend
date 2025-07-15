public class Role
{
    public int RoleID { get; set; }
    public string RoleName { get; set; }
    public string RoleDescription { get; set; }

    public ICollection<RolePermission> Permissions { get; set; }
}

public class Page
{
    public int PageID { get; set; }
    public string PageName { get; set; }
}

public class RolePermission
{
    public int RolePermissionID { get; set; }

    public int RoleID { get; set; }
    public Role Role { get; set; }

    public int PageID { get; set; }
    public Page Page { get; set; }

    public bool IsCreate { get; set; }
    public bool IsEdit { get; set; }
    public bool IsDelete { get; set; }
    public bool IsExport { get; set; }
}