# Recipes

These pages compose the components that ship. Shared parameters are in [Primitives](primitives.md). Import each component's namespace, and alias `StackSpacing` when a page uses both `VStack` and `HStack`. See [Concepts](concepts.md).

## A form

The parent owns `name`. An empty name disables Save and shows a label. The library has no validation component.

```razor
@page "/join"
@using ReactorStack.Primitives
@using ReactorStack.Theme
@using ReactorStack.Layout.VStack
@using ReactorStack.Controls.Button
@using ReactorStack.Controls.Entry
@using ReactorStack.Controls.Label

<ThemeProvider Theme="AppTheme.Default">
    <VStack Spacing="StackSpacing.Md" Padding="LayoutSpacing.Lg">
        <Label Heading="1" Text="Join" />
        <Entry @bind-Text="name" Placeholder="Name" OnCompleted="Save" />
        @if (string.IsNullOrWhiteSpace(name))
        {
            <Label Text="Name is required." TextColor="hsl(var(--destructive))" />
        }
        <Button Text="Save" IsEnabled="@(!string.IsNullOrWhiteSpace(name))" OnClicked="Save" />
    </VStack>
</ThemeProvider>

@code {
    private string? name;

    private void Save()
    {
    }
}
```

`TextColor` is a CSS color. `hsl(var(--destructive))` reads the theme channel that `ThemeProvider` writes.

## A card

`Border` supplies the stroke and the inset. `VStack` stacks the title, the copy, and the action.

```razor
<Border Padding="LayoutSpacing.Lg" StrokeShape="1rem">
    <VStack Spacing="StackSpacing.Sm">
        <Label Heading="2" Text="Notes" />
        <Label Text="A short note kept with the primitives." />
        <Button Text="Open" OnClicked="Open" />
    </VStack>
</Border>
```

## A list

Give the collection a size on the scrolling axis. `TGroup` is `object` when the source is a flat list.

```razor
<CollectionView TItem="string" TGroup="object" ItemsSource="names" ItemSpacing="8" SelectionMode="SelectionMode.Single" Height="12rem">
    <EmptyView>
        <Label Text="No names yet." />
    </EmptyView>
    <ItemTemplate Context="name">
        <Label Text="@name" Padding="LayoutSpacing.Sm" />
    </ItemTemplate>
</CollectionView>
```

## A dialog

`Open` is parent state. `OnDismiss` and the buttons set it back to false.

```razor
<Button Text="Review" OnClicked="@(() => open = true)" />
<Dialog Open="@open" Title="Save changes" OnDismiss="@(() => open = false)">
    <VStack Spacing="StackSpacing.Md">
        <Label Text="Keep the edits?" />
        <Button Text="Save" OnClicked="Save" />
    </VStack>
</Dialog>

@code {
    private bool open;

    private void Save() => open = false;
}
```

## A themed page

`with` copies `AppTheme.Default` and replaces the primary channel. The same spacing and radius scales stay in place.

```razor
@page "/"
@using ReactorStack.Theme
@using ReactorStack.Primitives
@using ReactorStack.Layout.VStack
@using ReactorStack.Controls.Button
@using ReactorStack.Controls.Label

<ThemeProvider Theme="Forest">
    <VStack Spacing="StackSpacing.Md" Padding="LayoutSpacing.Lg">
        <Label Heading="1" Text="Forest" />
        <Button Text="Save" OnClicked="Save" />
    </VStack>
</ThemeProvider>

@code {
    private static readonly AppTheme Forest = AppTheme.Default with
    {
        Colors = AppTheme.Default.Colors with
        {
            Primary = "142 72% 29%",
            PrimaryForeground = "0 0% 100%",
        },
    };

    private void Save()
    {
    }
}
```
