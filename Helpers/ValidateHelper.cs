using System.Text.RegularExpressions;
using YourProject.Constants;

public static class ValidationHelper
{
    public static string? CheckRequiredProperties<T>(T obj, params string[] propertyNames)
    {
        foreach (var propName in propertyNames)
        {
            var prop = typeof(T).GetProperty(propName);
            var value = prop?.GetValue(obj) as string;
            if (string.IsNullOrWhiteSpace(value))
            {
                return ValidationMessages.Required(propName); // or prop.Name
            }
        }
        return null;
    }

    public static string? CheckNumberOnlyProperties<T>(T obj, params string[] propertyNames)
    {
        foreach (var propName in propertyNames)
        {
            var prop = typeof(T).GetProperty(propName);
            var value = prop?.GetValue(obj) as string;
            Console.WriteLine($"Soong : {value}");
            if (string.IsNullOrEmpty(value) || !Regex.IsMatch(value, @"^\d+$"))
            {
                return ValidationMessages.MustBeNumeric(propName); // or prop.Name
            }
            if (value.Length > 10)
            {
                return ValidationMessages.MustMoreThanCharector(propName, 10);
            }
        }
        return null;
    }

    public static string? CheckPhoneNumberProperties<T>(T obj, params string[] propertyNames)
    {

        foreach (var propName in propertyNames)
        {
            var prop = typeof(T).GetProperty(propName);
            var value = prop?.GetValue(obj) as string;
            if (value?.Length > 10)
            {
                return ValidationMessages.MustMoreThanCharector(propName, 10);
            }
        }
        return null;
    }
}