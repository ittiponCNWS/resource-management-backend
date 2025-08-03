public class BaseRolePermissionDto
{
    public string roleName { get; set; }
    public string roleDescription { get; set; }
    public List<PermissionDto> permissions { get; set; }
}

public class UpdateRolePermissionDto : BaseRolePermissionDto
{
    public int roleID { get; set; }
}

public class RolePermissionByIDResDto : BaseRolePermissionDto
{
    public int roleID { get; set; }
}
public class PermissionDto
{
    public int pageID { get; set; }
    public string pageName { get; set; }
    // public bool isView { get; set; }
    public bool isCreate { get; set; }
    public bool isEdit { get; set; }
    public bool isDelete { get; set; }
    public bool isExport { get; set; }
}
