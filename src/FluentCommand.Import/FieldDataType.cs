using System.Text.Json.Serialization;

namespace FluentCommand.Import;

/// <summary>
/// Specifies the portable data type of an import field.
/// </summary>
/// <remarks>
/// Values are explicitly numbered to keep binary serialization stable. Add new members to the end only.
/// </remarks>
[JsonConverter(typeof(JsonStringEnumConverter<FieldDataType>))]
public enum FieldDataType
{
    /// <summary>
    /// A <see cref="string"/> value.
    /// </summary>
    String = 0,
    /// <summary>
    /// A <see cref="bool"/> value.
    /// </summary>
    Boolean = 1,
    /// <summary>
    /// A <see cref="byte"/> value.
    /// </summary>
    Byte = 2,
    /// <summary>
    /// A <see cref="short"/> value.
    /// </summary>
    Int16 = 3,
    /// <summary>
    /// An <see cref="int"/> value.
    /// </summary>
    Int32 = 4,
    /// <summary>
    /// A <see cref="long"/> value.
    /// </summary>
    Int64 = 5,
    /// <summary>
    /// A <see cref="ushort"/> value.
    /// </summary>
    UInt16 = 6,
    /// <summary>
    /// A <see cref="uint"/> value.
    /// </summary>
    UInt32 = 7,
    /// <summary>
    /// A <see cref="ulong"/> value.
    /// </summary>
    UInt64 = 8,
    /// <summary>
    /// A <see cref="float"/> value.
    /// </summary>
    Single = 9,
    /// <summary>
    /// A <see cref="double"/> value.
    /// </summary>
    Double = 10,
    /// <summary>
    /// A <see cref="decimal"/> value.
    /// </summary>
    Decimal = 11,
    /// <summary>
    /// A <see cref="System.DateTime"/> value.
    /// </summary>
    DateTime = 12,
    /// <summary>
    /// A <see cref="System.DateTimeOffset"/> value.
    /// </summary>
    DateTimeOffset = 13,
    /// <summary>
    /// A date only value. Maps to <c>System.DateOnly</c> on .NET 6 or greater.
    /// </summary>
    DateOnly = 14,
    /// <summary>
    /// A time only value. Maps to <c>System.TimeOnly</c> on .NET 6 or greater.
    /// </summary>
    TimeOnly = 15,
    /// <summary>
    /// A <see cref="System.TimeSpan"/> value.
    /// </summary>
    TimeSpan = 16,
    /// <summary>
    /// A <see cref="System.Guid"/> value.
    /// </summary>
    Guid = 17,
}
