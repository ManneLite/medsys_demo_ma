using App;
using System.Diagnostics;

List<User> users = new();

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
}

static void TryClear()
{
    try{Console.Clear();}catch{}
}
