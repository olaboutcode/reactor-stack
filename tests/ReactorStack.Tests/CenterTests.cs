using ReactorStack.Layout.Center;

namespace ReactorStack.Tests;

public sealed class CenterTests
{
    [Fact]
    public void Default_fills_the_parent_and_centers_both_axes()
    {
        var classes = CenterClasses.Build(null);

        Assert.Equal("flex h-full w-full items-center justify-center", classes);
    }

    [Fact]
    public void Extra_class_is_appended()
    {
        var classes = CenterClasses.Build(" bg-[hsl(var(--muted))] ");

        Assert.Equal("flex h-full w-full items-center justify-center bg-[hsl(var(--muted))]", classes);
    }
}
