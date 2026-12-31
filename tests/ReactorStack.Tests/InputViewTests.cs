using Microsoft.AspNetCore.Components;

using ReactorStack.Primitives;

namespace ReactorStack.Tests;

public sealed class InputViewTests
{
    [Fact]
    public async Task Change_reports_the_next_text_and_keeps_the_parameter()
    {
        string? bound = null;
        TextChangedEventArgs? change = null;
        var order = new List<string>();
        var view = new TextProbe();
        view.Listen(
            "Ada",
            value =>
            {
                order.Add("bind");
                bound = value;
            },
            value =>
            {
                order.Add("event");
                change = value;
            });

        await view.Type("Lovelace");

        Assert.Equal("Ada", view.Text);
        Assert.Equal("Lovelace", bound);
        Assert.NotNull(change);
        Assert.Equal("Ada", change.OldTextValue);
        Assert.Equal("Lovelace", change.NewTextValue);
        Assert.Equal(["bind", "event"], order);
    }

    [Fact]
    public async Task Empty_text_is_reported()
    {
        var bound = "pending";
        TextChangedEventArgs? change = null;
        var view = new TextProbe();
        view.Listen(null, value => bound = value, value => change = value);

        await view.Type(string.Empty);

        Assert.Null(view.Text);
        Assert.Equal(string.Empty, bound);
        Assert.NotNull(change);
        Assert.Null(change.OldTextValue);
        Assert.Equal(string.Empty, change.NewTextValue);
    }

    [Fact]
    public async Task Same_text_does_not_report()
    {
        var reports = 0;
        var view = new TextProbe();
        view.Listen("Ada", _ => reports++, _ => reports++);

        await view.Type("Ada");

        Assert.Equal(0, reports);
        Assert.Equal("Ada", view.Text);

        var empty = new TextProbe();
        empty.Listen(null, _ => reports++, _ => reports++);

        await empty.Type(null);

        Assert.Equal(0, reports);
        Assert.Null(empty.Text);
    }

    private static readonly object Receiver = new();

    private sealed class TextProbe : InputView
    {
        public void Listen(string? text, Action<string?> bind, Action<TextChangedEventArgs> change)
        {
            Text = text;
            TextChanged = EventCallback.Factory.Create<string?>(Receiver, bind);
            OnTextChanged = EventCallback.Factory.Create<TextChangedEventArgs>(Receiver, change);
        }

        public Task Type(string? next) => ReportText(next);
    }
}
