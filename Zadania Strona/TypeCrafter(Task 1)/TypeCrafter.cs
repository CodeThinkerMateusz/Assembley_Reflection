using System.Globalization;
using System.Reflection;

namespace TypeCrafter;

public class ParseException : Exception
{
    public ParseException() { }

    public ParseException(string message) 
        : base(message) { }

    public ParseException(string message, Exception innerException) 
        : base(message, innerException) { }
}

public static class TypeCrafter
{
    public static T CraftInstance<T>()
    {
        Type type = typeof(T);
        if(type.GetConstructor(Type.EmptyTypes) is null)
        {
            throw new InvalidOperationException($"Type {type.Name} must have a public parameterless constructor.");
        }
        var instance = (T)Activator.CreateInstance(type)!;
        foreach(var prop in type.GetProperties())
        {
            // do TRY PARSE 
            bool impIPrasable = prop.PropertyType.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IParsable<>));

            if (prop.PropertyType == typeof(string))
            {
                prop.SetValue(instance, Console.ReadLine());
            }
            else if(prop.PropertyType.GetMethods(BindingFlags.Public | BindingFlags.Static).FirstOrDefault(m => m.Name == "TryParse") is not null || impIPrasable)
            {
                var read = Console.ReadLine();
                //var method = prop.PropertyType.GetMethod("TryParse", BindingFlags.Public | BindingFlags.Static);
                // metoda  nie  nalezy do konkretnej instancji obiektu tylko do typu nalezy do int a  nie  do klasy chyba  
                //var param = method.GetParameters().Length;

                var method3 = prop.PropertyType.GetMethods(BindingFlags.Public | BindingFlags.Static)
                    .FirstOrDefault(m => m.Name == "TryParse" && m.GetParameters().Length == 3 && m.GetParameters()[0].ParameterType == typeof(string));
                var method_2 = prop.PropertyType.GetMethods(BindingFlags.Public | BindingFlags.Static)
                    .FirstOrDefault(m => m.Name == "TryParse" && m.GetParameters().Length == 2 && m.GetParameters()[0].ParameterType == typeof(string));
                var args_3 = new object?[] { read, CultureInfo.InvariantCulture , null };
                var args_2 = new object?[] { read, null };
                if(method3 is not null)
                {
                    bool ok = (bool)method3.Invoke(null, args_3);
                    if (!ok) throw new ParseException($"Cannot parse '{read}' as {prop.PropertyType}");
                    prop.SetValue(instance, args_3[^1]);
                }
                else if(method_2 is not null)
                {
                    bool ok = (bool)method_2.Invoke(null, args_2);
                    if (!ok) throw new ParseException($"Cannot parse '{read}' as {prop.PropertyType}");
                    prop.SetValue(instance, args_2[^1]);
                }
            }
            else
            {
                //szblon z T 
                var type_crafter = typeof(TypeCrafter).GetMethod(nameof(CraftInstance));
                // trzeba sprawdzic co to T 
                var param = type_crafter.MakeGenericMethod(prop.PropertyType);
                // pierwszy null bo metoda jest  sattyczna  
                var result = param.Invoke(null , null);
                prop.SetValue(instance, result);
            }
        }
        return instance;
    }
}