namespace App;

record User(string SSN, string Password, string Name)
{
    public List<Permission> Permissions = new();

    public bool IsAllowed(Permission permission)
    {
        return Permissions.Contains(permission);
    }

    public void PermissionToggle(Permission permission)
    {
        if(Permissions.Contains(permission))
        {
            Permissions.Remove(permission);
        }
        else
        {
            Permissions.Add(permission);
        }
    }
}

