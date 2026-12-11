using System;
using System.ComponentModel;
using System.Reflection;

// TODO 1: Zdefiniuj atrybut SecretAttribute dziedziczący po Attribute.
// Dodaj [AttributeUsage(AttributeTargets.Property)], opcjonalny parametr string mask = "***"
// oraz właściwość Mask przechowującą tę maskę.

[AttributeUsage(AttributeTargets.Property)]
public class SecretAttribute : Attribute
{
    public string Mask { get; }
    public SecretAttribute(string mask = "***")
    {
        Mask = mask;
    }
}

// komentarz  do nauki 

// public object? Invoke(object? obj, object?[]? parameters)
// invoke  wywoluejmy na  MethodInfo  (MakeGenericMethod) 

public sealed class UserAccount
{
    public string Login { get; set; } = string.Empty;

    // TODO 2: Oznacz właściwość Password domyślnym atrybutem [Secret].
    [Secret]
    public string Password { get; set; } = string.Empty;

    // TODO 3: Oznacz właściwość ApiKey atrybutem z własną maską, np. [Secret("[HIDDEN]")].
    [Secret("Hidden")]
    public string ApiKey { get; set; } = string.Empty;

    public int FailedLogins { get; set; }
}

public static class ObjectDumper
{
    public static void Dump(object? obj)
    {
        if (obj is null)
        {
            Console.WriteLine("<null>");
            return;
        }

        Type typ = obj.GetType();

        PropertyInfo[] properties = typ.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        // TODO 4: Pobierz typ runtime obiektu (obj.GetType()) oraz jego publiczne właściwości instancyjne
        // (BindingFlags.Public | BindingFlags.Instance).

        // TODO 5: Wypisz nagłówek z nazwą typu, np. Console.WriteLine($"=== {type.Name} ===");
        Console.WriteLine($"{typ.Name}");

        // TODO 6: Przejdź po każdej właściwości:
        // - sprawdź przez GetCustomAttribute<SecretAttribute>(), czy ma atrybut SecretAttribute,
        // - jeśli tak: wypisz "{prop.Name}: {secret.Mask}",
        // - jeśli nie: pobierz wartość przez prop.GetValue(obj) i wypisz "{prop.Name}: {value ?? "<null>"}".

        foreach(var prop in properties)
        {
            var secret = prop.GetCustomAttribute<SecretAttribute>();
            if(secret is null)
            {
                var value = prop.GetValue(obj);
                Console.WriteLine($"{prop.Name}: {value ?? "<null>"}");
            }
            else
            {
                Console.WriteLine($"{prop.Name}: {secret.Mask}");
            }
        }

    }
}

public static class Program
{
    public static void Main()
    {
        var account = new UserAccount
        {
            Login = "mateusz",
            Password = "SuperTajneHaslo123!",
            ApiKey = "sk_live_987654321",
            FailedLogins = 0
        };

        ObjectDumper.Dump(account);
    }
}
