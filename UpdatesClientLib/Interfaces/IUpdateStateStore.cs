using IKP.Client.Updates.Models;

namespace IKP.Client.Updates.Interfaces;

/// <summary>
/// Keeps the state of the updates of the client between the runs of the client.
/// </summary>
public interface IUpdateStateStore
{
    /// <summary>
    /// Reads the state of the updates.
    /// </summary>
    /// <returns>The state of the updates.</returns>
    ClientUpdateState Load();

    /// <summary>
    /// Writes the state of the updates.
    /// </summary>
    /// <param name="state">The state of the updates.</param>
    void Save(ClientUpdateState state);
}
