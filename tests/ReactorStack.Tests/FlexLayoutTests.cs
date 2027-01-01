using ReactorStack.Layout.FlexLayout;
using ReactorStack.Primitives;
using ReactorStack.Theme;

namespace ReactorStack.Tests;

public sealed class FlexLayoutTests
{
    [Fact]
    public void Default_is_a_row()
    {
        var classes = Build();

        Assert.Equal(
            "flex reactor-flex flex-row flex-nowrap justify-start items-stretch content-stretch justify-self-stretch self-stretch",
            classes);
    }

    [Fact]
    public void Axes_wrap_and_position_choose_the_classes()
    {
        var classes = FlexLayoutClasses.Build(
            FlexDirection.ColumnReverse,
            FlexJustify.SpaceEvenly,
            FlexAlignContent.SpaceAround,
            FlexAlignItems.End,
            FlexPosition.Absolute,
            FlexWrap.Reverse,
            LayoutOptions.Fill,
            LayoutOptions.Fill,
            SpacingScale.None,
            null);

        Assert.Contains("flex-col-reverse", classes);
        Assert.Contains("flex-wrap-reverse", classes);
        Assert.Contains("justify-evenly", classes);
        Assert.Contains("items-end", classes);
        Assert.Contains("content-around", classes);
        Assert.Contains("relative reactor-flex-absolute", classes);
    }

    [Fact]
    public void Alignment_padding_and_class_are_appended()
    {
        var classes = FlexLayoutClasses.Build(
            FlexDirection.Column,
            FlexJustify.SpaceBetween,
            FlexAlignContent.Center,
            FlexAlignItems.Center,
            FlexPosition.Relative,
            FlexWrap.Wrap,
            LayoutOptions.Center,
            LayoutOptions.End,
            SpacingScale.Md,
            " uppercase ");

        Assert.StartsWith("flex reactor-flex flex-col flex-wrap justify-between items-center content-center ", classes);
        Assert.Contains(" justify-self-center self-end ", $" {classes} ");
        Assert.Contains(" p-[var(--spacing-md)] ", $" {classes} ");
        Assert.DoesNotContain("reactor-flex-absolute", classes);
        Assert.EndsWith("uppercase", classes);
    }

    [Fact]
    public void Unknown_values_throw()
    {
        var direction = Assert.Throws<ArgumentOutOfRangeException>(() => Build(direction: (FlexDirection)99));
        var justify = Assert.Throws<ArgumentOutOfRangeException>(() => Build(justifyContent: (FlexJustify)99));
        var content = Assert.Throws<ArgumentOutOfRangeException>(() => Build(alignContent: (FlexAlignContent)99));
        var items = Assert.Throws<ArgumentOutOfRangeException>(() => Build(alignItems: (FlexAlignItems)99));
        var position = Assert.Throws<ArgumentOutOfRangeException>(() => Build(position: (FlexPosition)99));
        var wrap = Assert.Throws<ArgumentOutOfRangeException>(() => Build(wrap: (FlexWrap)99));
        var padding = Assert.Throws<ArgumentOutOfRangeException>(() => Build(padding: (SpacingScale)99));

        Assert.Equal("direction", direction.ParamName);
        Assert.Equal("justifyContent", justify.ParamName);
        Assert.Equal("alignContent", content.ParamName);
        Assert.Equal("alignItems", items.ParamName);
        Assert.Equal("position", position.ParamName);
        Assert.Equal("wrap", wrap.ParamName);
        Assert.Equal("padding", padding.ParamName);
    }

    private static string Build(
        FlexDirection direction = FlexDirection.Row,
        FlexJustify justifyContent = FlexJustify.Start,
        FlexAlignContent alignContent = FlexAlignContent.Stretch,
        FlexAlignItems alignItems = FlexAlignItems.Stretch,
        FlexPosition position = FlexPosition.Relative,
        FlexWrap wrap = FlexWrap.NoWrap,
        SpacingScale padding = SpacingScale.None)
    {
        return FlexLayoutClasses.Build(
            direction,
            justifyContent,
            alignContent,
            alignItems,
            position,
            wrap,
            LayoutOptions.Fill,
            LayoutOptions.Fill,
            padding,
            null);
    }
}
