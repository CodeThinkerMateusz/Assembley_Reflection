using SharpArgs.Attributes;
using SharpArgs.Exceptions;
using System.Reflection;

namespace SharpArgs;

/// <summary>
/// An abstract base class for defining command-line option models.
/// Provides validation logic for flag and options.
/// </summary>
public abstract class SharpOptions
{
    private readonly List<PropertyInfo> _properties = [];

    public SharpOptions()
    {
    }

    /// <summary>
    /// Validates all properties marked with the <see cref="FlagAttribute"/>.
    /// </summary>
    /// <exception cref="InvalidTypeException">Thrown if a flag property is not of type <see cref="bool"/>.</exception>
    /// <exception cref="DuplicateValuesException{T}">Thrown if duplicate short names are found among flags.</exception>
    public virtual void ValidateFlags()
    {
        Type type = GetType();
        List<char> lista = new List<char>();
        foreach(var prop in type.GetProperties())
        {
            var flag_attr = prop.GetCustomAttribute<FlagAttribute>();
            if (flag_attr is null) continue;
            var shorts = flag_attr.Short;
            if(flag_attr is not null && prop.PropertyType != typeof(bool))
            {
                throw new InvalidTypeException(prop.PropertyType);
            }
            lista.Add(shorts);
        }
        var duplicates = lista.FindDuplicates();
        if (lista.FindDuplicates().Count > 0)
        {
            throw new DuplicateValuesException<char>(duplicates);
        }
    }

    /// <summary>
    /// Validates all properties marked with the <see cref="OptionAttribute"/>
    /// </summary>
    /// <exception cref="InvalidTypeException">Thrown if an option property's type is not a <see cref="string"/> and does not implement <see cref="IParsable{TSelf}"/>.</exception>
    public virtual void ValidateOptions()
    {
        Type type = GetType();
        foreach (var prop in type.GetProperties())
        {
            var flag_attr = prop.GetCustomAttribute<OptionAttribute>();
            if (flag_attr is null) continue;
            var is_parsable = prop.PropertyType.GetInterfaces().Any(p => p.IsGenericType && p.GetGenericTypeDefinition() == typeof(IParsable<>));
            
            if (prop.PropertyType != typeof(string) && !is_parsable) throw new InvalidTypeException(prop.PropertyType);

        }
    }

    /// <summary>
    /// Validates the entire options model by calling all individual validation methods.
    /// </summary>
    public void ValidateModel()
    {
        ValidateFlags();
        ValidateOptions();
    }
}