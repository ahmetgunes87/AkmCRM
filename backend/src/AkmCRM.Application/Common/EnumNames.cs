namespace AkmCRM.Application.Common;

public static class EnumNames
{
    public static string Of<T>(int value)
        where T : struct, Enum
    {
        T item = (T)Enum.ToObject(typeof(T), value);
        return Enum.IsDefined(item) ? item.GetDisplayName() : value.ToString();
    }
}
