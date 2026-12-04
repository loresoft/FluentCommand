using MessagePack;

namespace FluentCommand.Caching;

/// <summary>
/// A MessagePack implementation of IDistributedCacheSerializer
/// </summary>
/// <seealso cref="FluentCommand.Caching.IDistributedCacheSerializer" />
public class MessagePackCacheSerializer : IDistributedCacheSerializer
{
    private readonly MessagePackSerializerOptions _messagePackSerializerOptions;

    /// <summary>
    /// Gets the default <see cref="MessagePackSerializerOptions"/> used for caching.
    /// Types without attributes are serialized as maps of member names (contractless) and compressed using a Zstandard frame.
    /// </summary>
    /// <remarks>
    /// Nullable annotation validation is disabled so values read from a database, which may contain <see langword="null"/>
    /// in members declared non-nullable, can be cached.
    /// </remarks>
    public static MessagePackSerializerOptions DefaultOptions { get; } = CreateDefaultOptions();

    /// <summary>
    /// Initializes a new instance of the <see cref="MessagePackCacheSerializer"/> class.
    /// </summary>
    /// <param name="messagePackSerializerOptions">The message pack serializer options.</param>
    public MessagePackCacheSerializer(MessagePackSerializerOptions? messagePackSerializerOptions = null)
    {
        _messagePackSerializerOptions = messagePackSerializerOptions ?? DefaultOptions;
    }

    /// <summary>
    /// Deserializes the specified byte array into an instance of <typeparamref name="T" />.
    /// </summary>
    /// <typeparam name="T">The type to deserialize</typeparam>
    /// <param name="byteArray">The byte array to deserialize.</param>
    /// <returns>
    /// An instance of <typeparamref name="T" /> deserialized
    /// </returns>
    public T Deserialize<T>(byte[] byteArray)
    {
        var value = MessagePackSerializer.Deserialize<T>(byteArray, _messagePackSerializerOptions);
        return value;
    }

    /// <summary>
    /// Deserializes the specified byte array into an instance of <typeparamref name="T" />.
    /// </summary>
    /// <typeparam name="T">The type to deserialize</typeparam>
    /// <param name="byteArray">The byte array to deserialize.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    /// An instance of <typeparamref name="T" /> deserialized
    /// </returns>
    public Task<T> DeserializeAsync<T>(byte[] byteArray, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var value = MessagePackSerializer.Deserialize<T>(byteArray, _messagePackSerializerOptions);
        return Task.FromResult(value);
    }

    /// <summary>
    /// Serializes the specified instance to a byte array for caching.
    /// </summary>
    /// <typeparam name="T">The type to serialize</typeparam>
    /// <param name="instance">The instance to serialize.</param>
    /// <returns>
    /// The byte array of the serialized instance
    /// </returns>
    public byte[] Serialize<T>(T instance)
    {
        var value = MessagePackSerializer.Serialize(instance, _messagePackSerializerOptions);
        return value;
    }

    /// <summary>
    /// Serializes the specified instance to a byte array for caching.
    /// </summary>
    /// <typeparam name="T">The type to serialize</typeparam>
    /// <param name="instance">The instance to serialize.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    /// The byte array of the serialized instance
    /// </returns>
    public Task<byte[]> SerializeAsync<T>(T instance, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var value = MessagePackSerializer.Serialize(instance, _messagePackSerializerOptions);
        return Task.FromResult(value);
    }

    private static MessagePackSerializerOptions CreateDefaultOptions()
    {
        var factory = MessagePackFormatterFactory.Default.WithContractless();
        var resolver = new MessagePackFormatterResolver(factory)
        {
            ValidateNullableAnnotations = false,
        };

        return new MessagePackSerializerOptions(resolver).WithZstandardFrame();
    }
}
