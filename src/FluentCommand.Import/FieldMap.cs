using System.Text.Json.Serialization;

using MessagePack;

using HashCode = FluentCommand.Internal.HashCode;

namespace FluentCommand.Import;

/// <summary>
/// Represents a mapping between an import source field and its target field definition.
/// </summary>
[MessagePackObject(true)]
public class FieldMap : IEquatable<FieldMap>
{
    /// <summary>
    /// Gets or sets the zero-based index of the field in the import source.
    /// </summary>
    /// <value>
    /// The field index, or <c>null</c> if not specified.
    /// </value>
    [JsonPropertyName("index")]
    public int? Index { get; set; }

    /// <summary>
    /// Gets or sets the name of the field being mapped.
    /// </summary>
    /// <value>
    /// The name of the field.
    /// </value>
    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;

    /// <summary>
    /// Returns a string that represents the current <see cref="FieldMap"/> instance,
    /// including the field name and index.
    /// </summary>
    /// <returns>
    /// A <see cref="string"/> representation of this <see cref="FieldMap"/>.
    /// </returns>
    public override string ToString()
    {
        return $"Name: {Name}, Index: {Index}";
    }

    /// <inheritdoc />
    public bool Equals(FieldMap? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        return Index == other.Index
            && Name == other.Name;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return obj is FieldMap other && Equals(other);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return HashCode.Seed
            .Combine(Index)
            .Combine(Name);
    }
}
