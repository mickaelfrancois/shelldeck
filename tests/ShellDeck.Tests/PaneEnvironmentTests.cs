using System.Collections;
using ShellDeck.Pty;

namespace ShellDeck.Tests;

public sealed class PaneEnvironmentTests
{
    private static string[] Entries(string block) => block.TrimEnd('\0').Split('\0');

    [Fact]
    public void The_block_keeps_the_environment_adds_the_pane_and_ends_with_a_double_nul()
    {
        var block = PaneEnvironment.Block(new Hashtable { ["PATH"] = @"C:\bin", ["Alpha"] = "1" }, "abc");

        Assert.EndsWith("\0\0", block);
        Assert.Equal(["Alpha=1", "PATH=C:\\bin", "SHELLDECK_PANE=abc", "WSLENV=SHELLDECK_PANE"], Entries(block));
    }

    [Fact]
    public void The_pane_is_added_to_the_names_wsl_already_shares()
    {
        var block = PaneEnvironment.Block(new Hashtable { ["WSLENV"] = "WT_SESSION:USERPROFILE/p" }, "abc");

        Assert.Contains("WSLENV=WT_SESSION:USERPROFILE/p:SHELLDECK_PANE", Entries(block));
    }

    [Fact]
    public void The_pane_is_not_listed_twice_and_a_stale_value_is_replaced()
    {
        var block = PaneEnvironment.Block(new Hashtable { ["WSLENV"] = "SHELLDECK_PANE:X", ["shelldeck_pane"] = "old" }, "new");

        Assert.Equal(["SHELLDECK_PANE=new", "WSLENV=SHELLDECK_PANE:X"], Entries(block));
    }
}
