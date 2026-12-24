//Часть 1. Обычный enum
enum HttpStatus : short
{
    Ok = 200,
    BadRequest = 400,
    Unauthorized = 401,
    Forbidden = 403,
    NotFound = 404
}

class Program
{
    static void Main()
    {
        Console.WriteLine(HttpStatus.NotFound.ToString());
        Console.WriteLine((HttpStatus)401);
    }
}

//Часть 2. Флаговый enum
[Flags]
enum Roles
{
    None = 0,
    User = 1 << 0,
    Moderator = 1 << 1,
    Admin = 1 << 2
}

class Program
{
    static void Main()
    {
        Roles userRoles = Roles.User | Roles.Moderator;

        Console.WriteLine(userRoles.ToString());
        Console.WriteLine(userRoles.HasFlag(Roles.Admin));
        Console.WriteLine(userRoles.HasFlag(Roles.Moderator));
    }
}

//Часть 3. Методы Enum 
// 1. TryParse
bool result1 = Enum.TryParse<Roles>("Admin", out Roles role1);
Console.WriteLine(result1);
bool result2 = Enum.TryParse<Roles>("SuperAdmin", out Roles role2);
Console.WriteLine(result2); // Вернёт False, потому что такой роли нет

// 2. GetValues
foreach (HttpStatus status in Enum.GetValues<HttpStatus>())
{
    Console.WriteLine(status);
}

// 3. IsDefined
Console.WriteLine(Enum.IsDefined((HttpStatus)999)); // Вернёт False, потому что значения 999 нет в перечислении




//Часть 4. Мини-сценарий
Roles myRole = Roles.User | Roles.Moderator;
Console.WriteLine(myRole == Roles.Admin); // False, потому что myRole не равен Roles.Admin.

Console.WriteLine(myRole.HasFlag(Roles.Admin)); // False, потому что среди выбранных ролей нет Admin.

if (myRole.HasFlag(Roles.Admin))
{
    Console.WriteLine("Admin message");
}
else
{
    Console.WriteLine("User message");
}