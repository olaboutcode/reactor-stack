# Overlays

## Dialog

`ReactorStack.Overlays.Dialog`. An overlay. It stands outside `View`, so it has no alignment, size, or `IsEnabled` parameters.

`Open` shows a native modal dialog. `Title` is the heading. Child content is the body. `OnDismiss` runs when the backdrop is clicked or Escape is pressed, and the parent updates `Open`. Focus stays inside while the dialog is open.

```razor
<Dialog Open="@open" Title="Save changes" OnDismiss="Dismiss">
    <VStack Spacing="StackSpacing.Md">
        <Label Text="Keep the edits?" />
        <HStack Spacing="HStackSpacing.Sm">
            <Button Text="Save" OnClicked="Save" />
            <Button Text="Close" OnClicked="Dismiss" />
        </HStack>
    </VStack>
</Dialog>
```

`HStackSpacing` in that snippet needs an alias when the page also imports `VStack`:

```razor
@using HStackSpacing = ReactorStack.Layout.HStack.StackSpacing
```

Sample: `/dialog`.
