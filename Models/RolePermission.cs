using System.ComponentModel.DataAnnotations;

public class Role
{
    public int roleID { get; set; }
    [Required]
    public string roleName { get; set; }
    public string roleDescription { get; set; }

    public ICollection<RolePermission> permissions { get; set; }
}

public class Page
{
    public int pageID { get; set; }
    [Required]
    public string pageName { get; set; }
}

public class RolePermission
{
    public int rolePermissionID { get; set; }

    public int roleID { get; set; }
    public Role role { get; set; }

    public int pageID { get; set; }
    public Page page { get; set; }

    public bool isCreate { get; set; }
    public bool isEdit { get; set; }
    public bool isDelete { get; set; }
    public bool isExport { get; set; }
}