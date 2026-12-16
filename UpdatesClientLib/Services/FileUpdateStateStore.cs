using System.Text.Json;
using IKP.Client.Updates.Interfaces;
using IKP.Client.Updates.Models;

namespace IKP.Client.Updates.Services;

/// <summary>
/// Keeps the state of the updates of the client in the file of the work directory.
/// </summary>
public sealed class FileUpdateStateStore : IUpdateStateStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly string path;

    /// <summary>
    /// Initializes a new instance of the <see cref="FileUpdateStateStore"/> class.
    /// </summary>
    /// <param name="path">The path of the file with the state.</param>
    public FileUpdateStateStore(string path) => this.path = path;

    /// <inheritdoc/>
    public ClientUpdateState Load()
    {
        try
        {
            if (!File.Exists(path)) return new ClientUpdateState();

            string json = File.ReadAllText(path);

            return JsonSerializer.Deserialize<ClientUpdateState>(json, SerializerOptions) ?? new ClientUpdateState();
        }
        catch (IOException)
        {
            return new ClientUpdateState();
        }
        catch (UnauthorizedAccessException)
        {
            return new ClientUpdateState();
        }
        catch (JsonException)
        {
            return new ClientUpdateState();
        }
    }

    /// <inheritdoc/>
    public void Save(ClientUpdateState state)
    {
        string? directory = Path.GetDirectoryName(path);

        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

        File.WriteAllText(path, JsonSerializer.Serialize(state, SerializerOptions));
    }
}
