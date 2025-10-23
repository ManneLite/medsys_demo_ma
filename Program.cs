using App;
using System.Diagnostics;

List<User> users = new();
users.Add(new("a", "a", "manuel"));
users.Add(new("b", "b", "max"));

users[0].Permissions.Add(Permission.AddUser);
users[0].Permissions.Add(Permission.ModifyPermissions);

User? user_active = null;

bool running = true;

while(running)
{
    if(user_active == null)
    {
        TryClear();
        Console.Write("SSN: ");
        string? ssn = Console.ReadLine();

        TryClear();
        Console.Write("Password: ");
        string? password = Console.ReadLine();

        Debug.Assert(ssn != null);
        Debug.Assert(password != null);

        user_active = users.Find(u => u.SSN == ssn && u.Password == password);
    }
    else
    {
        TryClear();
        Console.WriteLine("=== MedSys === ");

        Dictionary<string, Permission> menu_options = new();
        int index = 1;
        foreach(Permission permission in user_active.Permissions)
        {
            menu_options[index.ToString()] = permission;
            string menu_text = $"[{index}] - ";
            switch(permission)
            {
                case Permission.AddUser: menu_text += "add new user"; break;
            }
            Console.WriteLine(menu_text);
            index += 1;
        }
        menu_options[index.ToString()] = Permission.Logout;
        Console.WriteLine($"[{index}] - logout");
        index += 1;
        menu_options[index.ToString()] = Permission.Quit;
        Console.WriteLine($"[{index}] - quit");

        string? input = Console.ReadLine();
        Debug.Assert(input != null);
        switch(menu_options[input])
        {
            case Permission.AddUser:
                Console.WriteLine("The ADD USER MENU");
                Console.ReadLine();
            break;

            case Permission.ModifyPermissions:
            {
                foreach(User user in users)
                {
                    Console.WriteLine($"[{user.SSN}] - {user.Name}");
                }
                Console.WriteLine("------------------");
                Console.Write("SSN: ");
                string? ssn = Console.ReadLine();
                Debug.Assert(ssn != null);
                User? user_edit = users.Find(u => u.SSN == ssn);
                if(user_edit != null)
                {
                    bool editing = true;
                    while(editing)
                    {
                        TryClear();
                        Console.WriteLine($"{user_edit.Name}'s permissions");
                        Permission[] permissions_all = Enum.GetValues<Permission>();
                        int option_max_num = 0;
                        for(int i = 0; i < permissions_all.Length; ++i)
                        {
                            Permission permission = permissions_all[i];
                            if(permission != Permission.Logout && permission != Permission.Quit)
                            {
                                Console.WriteLine($"[{i + 1}] - {permission} \t is allowed: {user_edit.IsAllowed(permission)}");
                                option_max_num += 1;
                            }
                        }
                        Console.WriteLine($"[1 - {option_max_num}] - toggle the permission");
                        Console.WriteLine("[f] - finish editing");
                        string? selected_option = Console.ReadLine();
                        Debug.Assert(selected_option != null);
                        if(selected_option == "f")
                        {
                            editing = false;
                        }
                        else if(int.TryParse(selected_option, out int selected_index))
                        {
                            Permission permission = permissions_all[selected_index - 1];
                            if(permission != Permission.Logout && permission != Permission.Quit)
                            {
                                user_edit.PermissionToggle(permission);
                            }
                        }
                    }
                }
            }break;

            case Permission.Logout:
                user_active = null;
            break;

            case Permission.Quit:
                running = false;
            break;
        }

    }
}

static void TryClear()
{
    try{Console.Clear();}catch{}
}
