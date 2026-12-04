using System.Text.Json.Serialization;

using MessagePack;

using HashCode = FluentCommand.Internal.HashCode;

namespace FluentCommand.Import;

/// <summary>
/// Represents the association between a field definition and its mapping information for an import operation.
/// </summary>
[MessagePackObject(true)]
public class ImportFieldMapping : IEquatable<ImportFieldMapping>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImportFieldMapping"/> class
    /// with the specified <see cref="FieldDefinition"/> and <see cref="FieldMap"/>.
    /// </summary>
    /// <param name="definition">The <see cref="FieldDefinition"/> describing the field's configuration.</param>
    /// <param name="fieldMap">The <see cref="FieldMap"/> containing mapping information, or <c>null</c> if not mapped.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="definition"/> is <c>null</c>.</exception>
    [JsonConstructor]
    [SerializationConstructor]
    public ImportFieldMapping(FieldDefinition definition, FieldMap? fieldMap = null)
    {
        Definition = definition ?? throw new ArgumentNullException(nameof(definition));
        FieldMap = fieldMap;
    }

    /// <summary>
    /// Gets the <see cref="FieldDefinition"/> describing the configuration and rules for the field.
    /// </summary>
    /// <value>
    /// The field definition.
    /// </value>
    [JsonPropertyName("definition")]
    public FieldDefinition Definition { get; }

    /// <summary>
    /// Gets the <see cref="FieldMap"/> containing mapping information for the field, or <c>null</c> if not mapped.
    /// </summary>
    /// <value>
    /// The field mapping.
    /// </value>
    [JsonPropertyName("fieldMap")]
    public FieldMap? FieldMap { get; }

    /// <inheritdoc />
    public bool Equals(ImportFieldMapping? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        return Definition.Equals(other.Definition)
            && Equals(FieldMap, other.FieldMap);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return obj is ImportFieldMapping other && Equals(other);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return HashCode.Seed
            .Combine(Definition)
            .Combine(FieldMap);
    }
}
