using System.Collections;
using System.Text;

namespace ShellDeck.Pty;

/// <summary>
/// The environment a pane's shell starts with: ours, plus <see cref="Variable"/> naming the pane. The name is added to
/// <c>WSLENV</c> so it also reaches a WSL shell, and from there the programs started in it (Claude Code), which lets a
/// tab command find the Claude Code process of a pane whatever its folder.
/// </summary>
public static class PaneEnvironment
{
    public const string Variable = "SHELLDECK_PANE";

    private const string Wslenv = "WSLENV";

    /// <summary>The environment block for CreateProcessW (<c>NAME=value\0…\0\0</c>), sorted by name as Windows expects.</summary>
    public static string Block(IDictionary current, string paneId)
    {
        var variables = new SortedDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (DictionaryEntry entry in current)
        {
            if (entry.Key is string name && name.Length > 0 && entry.Value is string value)
            {
                variables[name] = value;
            }
        }

        var shared = Share(variables.GetValueOrDefault(Wslenv));
        variables.Remove(Variable); // removed first: setting would keep the casing of an old entry
        variables.Remove(Wslenv);
        variables[Variable] = paneId;
        variables[Wslenv] = shared;

        var block = new StringBuilder();
        foreach (var (name, value) in variables)
        {
            block.Append(name).Append('=').Append(value).Append('\0');
        }

        return block.Append('\0').ToString();
    }

    private static string Share(string? wslenv)
    {
        var names = (wslenv ?? string.Empty).Split(':', StringSplitOptions.RemoveEmptyEntries);
        return names.Any(name => name.Split('/')[0] == Variable) ? string.Join(':', names) : string.Join(':', [.. names, Variable]);
    }
}
