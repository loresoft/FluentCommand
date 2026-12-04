using System.Text.Json;

using FluentCommand.Import;

namespace FluentCommand.SqlServer.Tests;

public class ImportEqualityTests
{
    [Fact]
    public void FieldMapEquality()
    {
        var left = new FieldMap { Name = "Email", Index = 1 };
        var right = new FieldMap { Name = "Email", Index = 1 };
        var different = new FieldMap { Name = "Email", Index = 2 };

        left.Equals(right).Should().BeTrue();
        left.GetHashCode().Should().Be(right.GetHashCode());
        left.Equals(different).Should().BeFalse();
        left.Equals(null).Should().BeFalse();
    }

    [Fact]
    public void FieldDefinitionEquality()
    {
        var left = CreateField();
        var right = CreateField();

        left.Equals(right).Should().BeTrue();
        left.GetHashCode().Should().Be(right.GetHashCode());

        right.Expressions.Add("^other$");
        left.Equals(right).Should().BeFalse();

        right = CreateField();
        right.IsNullable = !left.IsNullable;
        left.Equals(right).Should().BeFalse();
    }

    [Fact]
    public void ImportDefinitionEquality()
    {
        var left = CreateDefinition();
        var right = CreateDefinition();

        left.Equals(right).Should().BeTrue();
        left.GetHashCode().Should().Be(right.GetHashCode());

        right.Fields[0].DisplayName = "Changed";
        left.Equals(right).Should().BeFalse();
    }

    [Fact]
    public void ImportFieldMappingEquality()
    {
        var left = new ImportFieldMapping(CreateField(), new FieldMap { Name = "Email", Index = 0 });
        var right = new ImportFieldMapping(CreateField(), new FieldMap { Name = "Email", Index = 0 });
        var unmapped = new ImportFieldMapping(CreateField());

        left.Equals(right).Should().BeTrue();
        left.GetHashCode().Should().Be(right.GetHashCode());
        left.Equals(unmapped).Should().BeFalse();
        unmapped.Equals(new ImportFieldMapping(CreateField())).Should().BeTrue();
    }

    [Fact]
    public void ImportDefinitionJsonRoundTripIsEqual()
    {
        var definition = CreateDefinition();

        var json = JsonSerializer.Serialize(definition, ImportJsonContext.Default.ImportDefinition);
        var deserialized = JsonSerializer.Deserialize(json, ImportJsonContext.Default.ImportDefinition);

        deserialized.Should().NotBeNull();
        deserialized.Equals(definition).Should().BeTrue();
        deserialized.GetHashCode().Should().Be(definition.GetHashCode());
    }

    [Fact]
    public void HashSetUsesValueEquality()
    {
        var set = new HashSet<FieldDefinition> { CreateField(), CreateField() };

        set.Should().HaveCount(1);
    }

    private static FieldDefinition CreateField()
    {
        return new FieldDefinition
        {
            Name = "EmailAddress",
            DisplayName = "Email Address",
            DataType = FieldDataType.String,
            IsRequired = true,
            TranslatorKey = "email",
            Expressions = ["^email$", "e-mail"]
        };
    }

    private static ImportDefinition CreateDefinition()
    {
        return ImportDefinition.Build(b => b
            .Name("User")
            .TargetTable("dbo.User")
            .MaxErrors(10)
            .ValidatorKey("user")
            .Field(f => f
                .FieldName("EmailAddress")
                .DisplayName("Email Address")
                .DataType<string>()
                .Required()
                .Expression("^email$")
            )
            .Field(f => f
                .FieldName("LockoutCount")
                .DataType<int?>()
            )
        );
    }
}
