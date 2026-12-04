namespace FluentCommand.Import;

/// <summary>
/// Provides conversion between <see cref="FieldDataType"/> and .NET <see cref="Type"/>.
/// </summary>
public static class FieldDataTypeExtensions
{
    private static readonly Dictionary<Type, FieldDataType> _typeMap = new()
    {
        { typeof(string), FieldDataType.String },
        { typeof(bool), FieldDataType.Boolean },
        { typeof(byte), FieldDataType.Byte },
        { typeof(short), FieldDataType.Int16 },
        { typeof(int), FieldDataType.Int32 },
        { typeof(long), FieldDataType.Int64 },
        { typeof(ushort), FieldDataType.UInt16 },
        { typeof(uint), FieldDataType.UInt32 },
        { typeof(ulong), FieldDataType.UInt64 },
        { typeof(float), FieldDataType.Single },
        { typeof(double), FieldDataType.Double },
        { typeof(decimal), FieldDataType.Decimal },
        { typeof(DateTime), FieldDataType.DateTime },
        { typeof(DateTimeOffset), FieldDataType.DateTimeOffset },
#if NET6_0_OR_GREATER
        { typeof(DateOnly), FieldDataType.DateOnly },
        { typeof(TimeOnly), FieldDataType.TimeOnly },
#endif
        { typeof(TimeSpan), FieldDataType.TimeSpan },
        { typeof(Guid), FieldDataType.Guid },
    };

    /// <summary>
    /// Gets the .NET <see cref="Type"/> for the specified <see cref="FieldDataType"/>.
    /// </summary>
    /// <param name="dataType">The field data type.</param>
    /// <param name="isNullable">When <c>true</c>, value types are returned as <see cref="Nullable{T}"/>.</param>
    /// <returns>The .NET <see cref="Type"/> for the data type.</returns>
    /// <exception cref="NotSupportedException">Thrown when the data type is not supported on the current platform.</exception>
    public static Type ToType(this FieldDataType dataType, bool isNullable = false)
    {
        var type = dataType switch
        {
            FieldDataType.String => typeof(string),
            FieldDataType.Boolean => typeof(bool),
            FieldDataType.Byte => typeof(byte),
            FieldDataType.Int16 => typeof(short),
            FieldDataType.Int32 => typeof(int),
            FieldDataType.Int64 => typeof(long),
            FieldDataType.UInt16 => typeof(ushort),
            FieldDataType.UInt32 => typeof(uint),
            FieldDataType.UInt64 => typeof(ulong),
            FieldDataType.Single => typeof(float),
            FieldDataType.Double => typeof(double),
            FieldDataType.Decimal => typeof(decimal),
            FieldDataType.DateTime => typeof(DateTime),
            FieldDataType.DateTimeOffset => typeof(DateTimeOffset),
#if NET6_0_OR_GREATER
            FieldDataType.DateOnly => typeof(DateOnly),
            FieldDataType.TimeOnly => typeof(TimeOnly),
#endif
            FieldDataType.TimeSpan => typeof(TimeSpan),
            FieldDataType.Guid => typeof(Guid),
            _ => throw new NotSupportedException($"Field data type '{dataType}' is not supported on this platform."),
        };

        return isNullable && type.IsValueType
            ? typeof(Nullable<>).MakeGenericType(type)
            : type;
    }

    /// <summary>
    /// Tries to get the <see cref="FieldDataType"/> for the specified .NET <see cref="Type"/>.
    /// Nullable value types and enums are resolved to their underlying types.
    /// </summary>
    /// <param name="type">The .NET type to convert.</param>
    /// <param name="dataType">When this method returns, contains the matching <see cref="FieldDataType"/> if found.</param>
    /// <param name="isNullable">When this method returns, indicates whether <paramref name="type"/> is a <see cref="Nullable{T}"/> value type.</param>
    /// <returns><c>true</c> if a matching <see cref="FieldDataType"/> was found; otherwise, <c>false</c>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="type"/> is <c>null</c>.</exception>
    public static bool TryGetFieldDataType(this Type type, out FieldDataType dataType, out bool isNullable)
    {
        if (type == null)
            throw new ArgumentNullException(nameof(type));

        var underlyingType = Nullable.GetUnderlyingType(type);
        isNullable = underlyingType != null;

        var resolvedType = underlyingType ?? type;
        if (resolvedType.IsEnum)
            resolvedType = Enum.GetUnderlyingType(resolvedType);

        return _typeMap.TryGetValue(resolvedType, out dataType);
    }
}
