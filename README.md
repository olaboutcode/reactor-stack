# Reactor.Stack

[![CI](https://github.com/olaboutcode/reactor-stack/actions/workflows/ci.yml/badge.svg)](https://github.com/olaboutcode/reactor-stack/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/vpre/Reactor.Stack.svg)](https://www.nuget.org/packages/Reactor.Stack/)

Blazor components with a [MauiReactor](https://github.com/adospace/reactorui-maui) shape. Layout and controls that make sense on the web stay declarative. Theme values live in C#. Tailwind reads them as CSS custom properties. A component is a small Razor file you can own and edit.

Base primitives come first. Later components are composed from them and follow the shadcn look.

The package id is `Reactor.Stack`. The root namespace is `ReactorStack`, and each folder adds a segment (`ReactorStack.Theme`). The library targets `net11.0`.

`AppTheme`, `ThemeProvider`, `VStack`, `HStack`, `Grid`, `ScrollView`, `VScrollView`, `HScrollView`, `FlexLayout`, `AbsoluteLayout`, `CollectionView`, `CarouselView`, `BoxView`, `Border`, `Button`, `Entry`, `SearchBar`, `Editor`, `Label`, `Image`, `ImageButton`, `WebView`, `CheckBox`, `Switch`, `RadioButton`, `Slider`, `Stepper`, `Dropdown`, `Picker`, `Calendar`, `DatePicker`, `TimePicker`, `ActivityIndicator`, `ProgressBar`, and `Dialog` ship now. `View`, `Layout`, and `InputView` are the shared bases. The other layout, controls, and overlays are the open [New Component](https://github.com/olaboutcode/reactor-stack/issues?q=is%3Aopen+label%3A%22New%20Component%22) issues.

## Structure

```
ReactorStack.slnx
src/ReactorStack/             packable Razor class library
samples/ReactorStack.Web/     Blazor Web App, Interactive Server
tests/ReactorStack.Tests/
```

Theme types live in `Theme` (`ReactorStack.Theme`). `View`, `Layout`, `InputView`, `LayoutOptions`, `LayoutAlignment`, `LayoutSpacing`, and `TextAlignment` live in `Primitives` (`ReactorStack.Primitives`). `View` does not render. `Layout` adds `Padding` and `IsClippedToBounds`. `InputView` adds the shared text members and the text style. Each component lives in its own directory under `Layout`, `Controls`, or `Overlays`, and that directory is the namespace. `VStack` is `ReactorStack.Layout.VStack`. `HStack` is `ReactorStack.Layout.HStack`. `Grid` is `ReactorStack.Layout.Grid`. `ScrollView`, `VScrollView`, and `HScrollView` are `ReactorStack.Layout.ScrollView`. The oriented scroll views inherit `ScrollView` and set the orientation. `FlexLayout` is `ReactorStack.Layout.FlexLayout`. `AbsoluteLayout` is `ReactorStack.Layout.AbsoluteLayout`. `CollectionView` is `ReactorStack.Layout.CollectionView`. `CarouselView` is `ReactorStack.Layout.CarouselView`. `BoxView` is `ReactorStack.Controls.BoxView`. `Border` is `ReactorStack.Layout.Border`. `Button` is `ReactorStack.Controls.Button`. `Entry` is `ReactorStack.Controls.Entry`. `SearchBar` is `ReactorStack.Controls.SearchBar`. `Editor` is `ReactorStack.Controls.Editor`. `Label` is `ReactorStack.Controls.Label`. `Image` is `ReactorStack.Controls.Image`. `ImageButton` is `ReactorStack.Controls.ImageButton`. `WebView` is `ReactorStack.Controls.WebView`. `CheckBox` is `ReactorStack.Controls.CheckBox`. `Switch` is `ReactorStack.Controls.Switch`. `RadioButton` is `ReactorStack.Controls.RadioButton`. `Slider` is `ReactorStack.Controls.Slider`. `Stepper` is `ReactorStack.Controls.Stepper`. `Dropdown` is `ReactorStack.Controls.Dropdown`. `Picker` is `ReactorStack.Controls.Picker`. `Calendar` is `ReactorStack.Controls.Calendar`. `DatePicker` is `ReactorStack.Controls.DatePicker`. `TimePicker` is `ReactorStack.Controls.TimePicker`. `ActivityIndicator` is `ReactorStack.Controls.ActivityIndicator`. `ProgressBar` is `ReactorStack.Controls.ProgressBar`. `Dialog` is `ReactorStack.Overlays.Dialog`.

## Run the sample

```bash
dotnet run --project samples/ReactorStack.Web
```

The sample loads Tailwind from the CDN, sets Lexend as the typeface, and wraps the page in `ThemeProvider`. Related components share a page. Stacks are at `/stack`. The grid is at `/grid`. The scroll view is at `/scroll`. The flex layout is at `/flexlayout`. The absolute layout is at `/absolutelayout`. The collection view is at `/collectionview`. The carousel view is at `/carouselview`. The border is at `/border`. The button is at `/button`. The entry is at `/entry`. The search bar is at `/searchbar`. The editor is at `/editor`. The label is at `/label`. The image is at `/image`. The image button is at `/imagebutton`. The web view is at `/webview`. The checkbox is at `/checkbox`. The switch is at `/switch`. The radio button is at `/radiobutton`. The slider is at `/slider`. The stepper is at `/stepper`. The dropdown is at `/dropdown`. The picker is at `/picker`. The date picker is at `/datepicker`. The time picker is at `/timepicker`. The activity indicator is at `/activityindicator`. The progress bar is at `/progressbar`. The dialog is at `/dialog`.

```razor
<ThemeProvider Theme="AppTheme.Default">
    @Body
</ThemeProvider>
```

`VStack` stacks its children vertically. `HStack` stacks them horizontally. `Spacing` reads the theme scale, and each stack owns that type. `Padding` is `LayoutSpacing` on every layout.

Alignment is `HStart`, `HCenter`, `HEnd`, `HFill`, `VStart`, `VCenter`, `VEnd`, `VFill`, and `Center`. No flag means fill. A `VStack` honors the horizontal flags and stacks from the top. An `HStack` honors the vertical flags and stacks from the start. A `Grid` honors both. Every view also takes `Width`, `Height`, and `IsEnabled`. `IsEnabled` false marks the view inert. `Opacity` is a fraction from 0 to 1. `BackgroundColor` is a CSS color. `Background` is a CSS color or gradient and replaces `BackgroundColor`. `IsVisible` false removes the view from layout and keeps it in the tree. `ZIndex` is the stacking order. `Margin` is a theme spacing step on every side. `FlowDirection` is `MatchParent`, `LeftToRight`, or `RightToLeft`. `InputTransparent` true ignores pointer input. `TranslationX`, `TranslationY`, `Rotation`, `Scale`, `ScaleX`, and `ScaleY` share one transform. `IsClippedToBounds` clips a layout. On a scroll view it clips the outer frame, and the scrollport still scrolls. `TextColor` is a CSS color. On a button it replaces the primary foreground and the fill stays primary. On a picker and a date picker it colors the selected value, and the empty prompt stays muted. On a radio button it colors the content. `FontFamily` is a CSS font-family list. A semicolon or a brace is rejected. `FontSize` is a number of pixels and replaces the size class. A heading keeps its weight. A negative size, or a size that is not finite, is rejected. `FontAttributes` is `None`, `Bold`, `Italic`, or both. Unset keeps the current weight. `CharacterSpacing` is extra space between characters, in pixels. A value that is not finite is rejected. `TextTransform` is `None`, `Lowercase`, or `Uppercase`. `Picker`, `DatePicker`, and `TimePicker` do not have it. `PlaceholderColor` colors the placeholder on an entry, an editor, and a search bar. Unset keeps the type the control already paints. A button is disabled. An image button is disabled. An entry is disabled. A search bar is disabled. An editor is disabled. A checkbox is disabled. A switch is disabled. A radio button is disabled. A slider is disabled. A stepper is disabled. A dropdown does not open. A picker is disabled. A calendar is inert. A date picker is disabled. A time picker is disabled. `BoxView` is a colored rectangle. `Color` is a theme color. `Fill` is a CSS color or gradient and replaces `Color`. `CornerRadius` is a theme radius. `Radius` is one length, or four lengths for the top-left, top-right, bottom-left, and bottom-right. A number is pixels. `Radius` replaces `CornerRadius`. The default size is 40 by 40 when that axis is not fill. `Width` and `Height` are CSS lengths. A value that is not a length is rejected.

```razor
<VStack Spacing="StackSpacing.Md">
    <BoxView HCenter CornerRadius="BoxRadius.Md" Width="4rem" Height="2.5rem" />
    <BoxView Color="BoxColor.Muted" CornerRadius="BoxRadius.Md" Width="4rem" Height="2.5rem" />
</VStack>

<Grid Class="h-28 grid-rows-1">
    <BoxView Center
             CornerRadius="BoxRadius.Md" Width="4rem" Height="2.5rem" />
</Grid>
```

`VScrollView` inherits `ScrollView` and scrolls one child vertically. `HScrollView` inherits it and scrolls one child horizontally. `ScrollView` also sets `Both` or `Neither`. A vertical scroll lets the child grow taller than the viewport and keeps the width inside it. A horizontal scroll lets the child grow wider and keeps the height inside it. `Neither` clips and does not scroll. `HorizontalScrollBarVisibility` and `VerticalScrollBarVisibility` are `Default`, `Always`, or `Never`. `Never` hides the bar and still scrolls. `ScrollX`, `ScrollY`, and `ContentSize` follow the browser. `Scrolled` fires for a user scroll and for `ScrollToAsync`. `ScrollToAsync` moves to a pixel position, or brings an element to `MakeVisible`, `Start`, `Center`, or `End`. Give the scrolling axis a size, or the scroll view grows with its child and does not scroll. `Padding` reads the theme scale and insets the scrollport.

```razor
<VScrollView Class="h-40">
    <VStack Spacing="StackSpacing.Md">
        <BoxView CornerRadius="BoxRadius.Md" Height="2.5rem" />
        <BoxView Color="BoxColor.Muted" CornerRadius="BoxRadius.Md" Height="2.5rem" />
    </VStack>
</VScrollView>
```

`CollectionView` is a `View`. `ItemsSource` lists the items. When `IsGrouped` is true it lists the groups, and each group enumerates its items. Set `TGroup` to `object` when the list is not grouped. `ItemTemplate` draws each item. Leave it unset and the item text is shown. `EmptyView` is the content when the source has no items. `Header` and `Footer` sit around the items. `ItemsLayout` is `VerticalList`, `HorizontalList`, `VerticalGrid`, or `HorizontalGrid`. The default is `VerticalList`. `Span` is the column count of a vertical grid and the row count of a horizontal grid. A span below 1 is rejected. A list ignores it. `ItemSpacing` is the gap on a list. `HorizontalItemSpacing` and `VerticalItemSpacing` are the gaps on a grid. A value below 0, or a value that is not finite, is rejected. `SnapPointsType` is `None`, `Mandatory`, or `MandatorySingle`. The default is `None`. `SnapPointsAlignment` is `Start`, `Center`, or `End`. Scroll bar visibility matches `ScrollView`. `RemainingItemsThreshold` reports when the items left past the viewport are at or under that count. The default is -1, which never reports. `ItemsUpdatingScrollMode` keeps the scroll offset, the visible items, or the last item. The default keeps the offset. `SelectionMode` is `None`, `Single`, or `Multiple`. `OnSelected`, `OnSelectedMany`, and `OnSelectionChanged` report the next selection. `GroupHeaderTemplate` and `GroupFooterTemplate` draw a group. `CanReorderItems` lets a drag move an item when the source is a resizable list. The dragged item takes the index it is dropped on. `CanMixGroups` lets that drag cross groups. The items are in the DOM. The viewport needs a size on the scrolling axis, or the view grows with its items. The role is `listbox` when selection is on, and `list` when it is off. `IsEnabled` false marks it inert.

```razor
<CollectionView TItem="string" TGroup="object" ItemsSource="names" ItemSpacing="8" SelectionMode="SelectionMode.Single">
    <ItemTemplate Context="name">
        <Label Text="@name" />
    </ItemTemplate>
</CollectionView>
```

`CarouselView` is a `View`. It does not inherit `CollectionView`. `ItemsSource` lists the items. `ItemTemplate` draws each item. Leave it unset and the item text is shown. `EmptyView` is the content when the source has no items. `ItemsLayout` is `HorizontalList` or `VerticalList`. The default is `HorizontalList`. One item fills the viewport on the scrolling axis. A grid is rejected. `Position` is the current index. `CurrentItem` is the item at that index. The two stay together. An index below 0, or past the last item, is rejected. An empty source keeps `Position` at 0 and `CurrentItem` null. Null `CurrentItem` follows `Position`. `OnPositionChanged` reports the previous and current index. `OnCurrentItemChanged` reports the previous and current item. `Loop` wraps a drag past either end. `IsSwipeEnabled` allows a drag to change the page. The default is true. The parent can still set `Position` when it is false. `IsScrollAnimated` scrolls smoothly. The default is true. False jumps. `IsBounceEnabled` allows overscroll past the ends. The default is true. False stops at the ends. `PeekAreaInsets` reveals the neighboring pages. One length insets the cross axis. Four lengths are the left, top, right, and bottom. Unset shows one page flush. A value below 0, or a value that is not finite, is rejected. `SnapPointsType` is `None`, `Mandatory`, or `MandatorySingle`. The default is `MandatorySingle`. `SnapPointsAlignment` is `Start`, `Center`, or `End`. The default is `Center`. Scroll bar visibility matches `ScrollView`. `RemainingItemsThreshold` reports when the items left past the viewport are at or under that count. The default is -1, which never reports. `ItemsUpdatingScrollMode` keeps the scroll offset, the visible items, or the last item. The default keeps the offset. The items are in the DOM. The viewport needs a size on the scrolling axis, or the view grows with its items. `IsEnabled` false marks it inert. A drag does not change the page.

```razor
<CarouselView TItem="string" ItemsSource="names" Position="index" CurrentItem="names[index]">
    <ItemTemplate Context="name">
        <Label Text="@name" />
    </ItemTemplate>
</CarouselView>
```

`Grid` places children in column order. `Columns` and `Rows` are tracks separated by a comma or a space: `*` and `2*` are star tracks, `Auto` sizes to the content, and a number is pixels. A CSS length such as `6rem` is also a track. Leave `Columns` unset for one star column. Leave `Rows` unset and rows stay implicit, so children keep flowing. `RowSpacing` and `ColumnSpacing` read the theme scale. `Padding` is `LayoutSpacing`. A child sets `GridColumn`, `GridRow`, `GridColumnSpan`, and `GridRowSpan` on itself. `/stack`, `/grid`, `/scroll`, `/flexlayout`, `/absolutelayout`, `/collectionview`, `/carouselview`, `/border`, `/button`, `/entry`, `/searchbar`, `/editor`, `/label`, `/image`, `/imagebutton`, `/webview`, `/checkbox`, `/switch`, `/radiobutton`, `/slider`, `/stepper`, `/dropdown`, `/picker`, `/datepicker`, `/timepicker`, `/activityindicator`, `/progressbar`, and `/dialog` show every spacing, alignment, padding, track list, gap, span, box color, radius, fill, scroll direction, flex layout, absolute layout, collection view, carousel view, border, button, entry, search bar, editor, label, image, image button, web view, checkbox, switch, radio button, slider, stepper, dropdown, picker, date picker, time picker, activity indicator, progress bar, and dialog.

`FlexLayout` lays children out with CSS flex. `Direction` defaults to `Row`. `JustifyContent` defaults to `Start`. `AlignItems` and `AlignContent` default to `Stretch`. `Wrap` defaults to `NoWrap`. `Position` defaults to `Relative`. `Absolute` takes each child out of the line. `Padding` comes from `Layout`. `IsEnabled` false marks it inert.

```razor
<FlexLayout Direction="FlexDirection.Row" JustifyContent="FlexJustify.SpaceBetween" Wrap="FlexWrap.Wrap">
    <BoxView Width="4rem" Height="2.5rem" />
    <BoxView Width="4rem" Height="2.5rem" />
</FlexLayout>
```

`AbsoluteLayout` places each child with `AbsoluteLayoutBounds` and `AbsoluteLayoutFlags`. Bounds are x, y, width, and height, separated by a comma or a space. `Auto` keeps that side at the child's size. A proportional side is a fraction of the layout from 0 to 1. The flag names are `None`, `XProportional`, `YProportional`, `WidthProportional`, `HeightProportional`, `PositionProportional`, `SizeProportional`, and `All`. `Padding` comes from `Layout`. `IsEnabled` false marks it inert. Give the layout a size. Absolute children do not give it one.

```razor
<AbsoluteLayout Width="16rem" Height="8rem">
    <BoxView AbsoluteLayoutBounds="0.5, 0.5, Auto, Auto" AbsoluteLayoutFlags="AbsoluteLayoutFlags.PositionProportional" Width="4rem" Height="2rem" />
</AbsoluteLayout>
```

`Border` wraps one child. `Padding` is `LayoutSpacing`. `Stroke` is a CSS color and defaults to `--border`. `StrokeThickness` is the width in pixels and defaults to 1. `StrokeShape` is one corner length, or four lengths for the top-left, top-right, bottom-left, and bottom-right. A number is pixels. Leave it unset and the radius reads `--radius`.

```razor
<Border Padding="LayoutSpacing.Md" StrokeThickness="2" StrokeShape="1rem">
    <BoxView Height="2.5rem">Inside</BoxView>
</Border>
```

`Button` is a button. `Text` is the label. Child content is the label when `Text` is unset. `OnClicked` runs on click. The theme paints the button. `TextColor` replaces the primary foreground and the fill stays primary. `FontFamily`, `FontSize`, `FontAttributes`, `CharacterSpacing`, and `TextTransform` style the label. `CornerRadius` is a number of pixels. Unset keeps `--radius`. `BorderWidth` is a number of pixels. Unset draws no border. When `BorderWidth` is set and `BorderColor` is unset, the border reads the theme border. `BorderColor` is a CSS color. `Padding` is a theme spacing step on every side. Unset keeps the theme inset. A negative radius or width, a value that is not finite, or a border color that is not a CSS color is rejected. `IsEnabled` false disables it.

```razor
<Button Text="Save" OnClicked="Save" />
```

`Entry` is a single-line field. `Text`, `Placeholder`, `MaxLength`, `IsReadOnly`, `TextChanged`, `OnTextChanged`, `TextColor`, `FontFamily`, `FontSize`, `FontAttributes`, `CharacterSpacing`, `TextTransform`, and `PlaceholderColor` come from `InputView`. `@bind-Text` writes the text through `TextChanged`. `OnTextChanged` reports the previous text and the next text. The field does not assign `Text`. `HorizontalTextAlignment` and `VerticalTextAlignment` are `Start`, `Center`, or `End`. Unset keeps the text at the start horizontally and centered vertically. `InputView` does not have them. `IsPassword` hides the text. `OnCompleted` runs when Enter is pressed. `IsEnabled` false disables the field. A negative `MaxLength` is rejected. Leave `MaxLength` unset and the field has no limit.

```razor
<Entry @bind-Text="name" Placeholder="Name" OnCompleted="Save" />
```

`SearchBar` is a search field. `Text`, `Placeholder`, `MaxLength`, `IsReadOnly`, `TextChanged`, `OnTextChanged`, `TextColor`, `FontFamily`, `FontSize`, `FontAttributes`, `CharacterSpacing`, `TextTransform`, and `PlaceholderColor` come from `InputView`. `@bind-Text` writes the text through `TextChanged`. `OnTextChanged` reports the previous text and the next text. The field does not assign `Text`. `HorizontalTextAlignment` and `VerticalTextAlignment` are `Start`, `Center`, or `End`. Unset keeps the text at the start horizontally and centered vertically. `InputView` does not have them. `OnSearchButtonPressed` runs when Enter is pressed. `IsEnabled` false disables the field. A negative `MaxLength` is rejected. Leave `MaxLength` unset and the field has no limit.

```razor
<SearchBar @bind-Text="query" Placeholder="Search" OnSearchButtonPressed="Search" />
```

`Editor` is a multi-line field. `Text`, `Placeholder`, `MaxLength`, `IsReadOnly`, `TextChanged`, `OnTextChanged`, `TextColor`, `FontFamily`, `FontSize`, `FontAttributes`, `CharacterSpacing`, `TextTransform`, and `PlaceholderColor` come from `InputView`. `@bind-Text` writes the text through `TextChanged`. `OnTextChanged` reports the previous text and the next text. The field does not assign `Text`. `HorizontalTextAlignment` and `VerticalTextAlignment` are `Start`, `Center`, or `End`. Unset keeps the text at the start. `InputView` does not have them. `AutoSize` is `Disabled` or `TextChanges`. `Disabled` keeps the height and scrolls. `TextChanges` grows and shrinks with the text. `OnCompleted` runs on Ctrl+Enter or Command+Enter. Enter adds a line. `IsEnabled` false disables the field.

```razor
<Editor @bind-Text="note" Placeholder="Note" AutoSize="EditorAutoSize.TextChanges" OnCompleted="Save" />
```

`Label` shows `Text`. The default element is a paragraph. `Heading` from 1 to 6 renders `h1` through `h6`. Leave `Heading` unset and the label stays a paragraph. The color reads `--foreground`. `TextColor` replaces it. `FontFamily`, `FontSize`, `FontAttributes`, `CharacterSpacing`, and `TextTransform` style the text. A heading keeps its weight when `FontSize` is set. `TextDecorations` is `None`, `Underline`, `Strikethrough`, or both. `LineHeight` is a multiplier of the font size. A value that is not greater than 0, or a value that is not finite, is rejected. `Padding` is a theme spacing step on every side. `HorizontalTextAlignment` and `VerticalTextAlignment` are `Start`, `Center`, or `End`. Unset keeps the text at the start. A level outside 1 through 6 is rejected.

```razor
<Label Text="Hello" />
<Label Heading="1" Text="Title" />
```

`Image` shows `Source`, a URL. `Alt` is required and is the accessible name. `Aspect` defaults to `AspectFit`, which contains the image. `AspectFill` covers the box. `Fill` stretches the image. `Center` keeps the image at its own size. A missing `Alt` is rejected.

```razor
<Image Source="mark.svg" Alt="Mark" />
<Image Source="mark.svg" Alt="Mark" Aspect="Aspect.AspectFill" Width="12rem" Height="8rem" />
```

`ImageButton` is a button that shows `Source`, a URL. `Alt` is required and is the accessible name. `Aspect` matches `Image`. `OnClicked` runs on click. A missing `Alt` is rejected. `CornerRadius` is a number of pixels. Unset keeps square corners. `BorderWidth` is a number of pixels. Unset draws no border. When `BorderWidth` is set and `BorderColor` is unset, the border reads the theme border. `BorderColor` is a CSS color. `Padding` is a theme spacing step on every side. Unset keeps no inset. A negative radius or width, a value that is not finite, or a border color that is not a CSS color is rejected. `IsEnabled` false disables the button.

```razor
<ImageButton Source="mark.svg" Alt="Mark" OnClicked="Open" />
```

`WebView` shows `Source`, a URL, in an iframe. `OnNavigated` reports that URL when the frame loads. A blank source omits the address. The frame title is the URL. `IsEnabled` false marks it inert.

```razor
<WebView Source="@page" OnNavigated="Visit" />
```

`CheckBox` is a checkbox. `IsChecked` is the state. `OnCheckedChanged` reports the next value, and the parent updates `IsChecked`. `Text` is the optional label. The box is 1.125rem. Checked, it is primary with a check. `Color` paints the checked box and its border. The check stays on the primary foreground. Unset keeps primary. A value that is not a CSS color is rejected. `IsEnabled` false disables it.

```razor
<CheckBox Text="Agree" IsChecked="@agree" OnCheckedChanged="Agree" />
```

`Switch` is a switch. `IsToggled` is the state. `OnToggled` reports the next value, and the parent updates `IsToggled`. `Text` is the optional label. The role is `switch`. The theme paints the track. `OnColor` is the track when on. Unset keeps primary. `OffColor` is the track when off. Unset keeps muted. `ThumbColor` is the knob. Unset keeps the theme background. A value that is not a CSS color is rejected. `IsEnabled` false disables it.

```razor
<Switch Text="Agree" IsToggled="@agree" OnToggled="Agree" />
```

`RadioButton` is a native radio button. `GroupName` forms the group. Buttons that share a name select as one group. `Value` is the option. `IsChecked` is the state. `OnCheckedChanged` reports the next value, and the parent updates `IsChecked`. `Content` is the optional label. `TextColor` colors `Content`. `FontFamily`, `FontSize`, `FontAttributes`, `CharacterSpacing`, and `TextTransform` style it. The theme paints the button. `IsEnabled` false disables it.

```razor
<RadioButton GroupName="color" Value="red" Content="Red" IsChecked="@(_color == "red")" OnCheckedChanged="@(value => Choose("red", value))" />
```

`Slider` is a native range. `Minimum` defaults to 0. `Maximum` defaults to 1. `Value` is the position. `OnValueChanged` reports the next value, and the parent updates `Value`. A value outside the range is shown at the nearest end. `Minimum` above `Maximum`, or a value that is not finite, is rejected. The theme paints the track. The knob is a circle. `MinimumTrackColor` is the filled part. Unset keeps primary. `MaximumTrackColor` is the empty part. Unset keeps muted. `ThumbColor` is the knob. Unset keeps the theme background. `ThumbImageSource` is a URL drawn on the knob. Unset keeps the circle. A track or thumb color that is not a CSS color is rejected. `IsEnabled` false disables it.

```razor
<Slider Value="@level" OnValueChanged="Level" />
```

`Stepper` steps `Value` by `Increment`. `Minimum` defaults to 0. `Maximum` defaults to 100. `Increment` defaults to 1. `OnValueChanged` reports the next value, and the parent updates `Value`. A value outside the range is shown at the nearest end. `Minimum` above `Maximum`, a value that is not finite, or an increment that is not greater than 0 is rejected. Two buttons step the value. `IsEnabled` false disables them.

```razor
<Stepper Value="@count" OnValueChanged="Change" />
```

`Dropdown` is a trigger and a dropped view. The trigger can be any content. The dropped view can be any content. It is at least as wide as the trigger, paints above the controls after it, and opens above the trigger when more room is there. `FitContent` sizes the panel to its content. Escape and a click outside close it. `IsEnabled` false does not open it. `Picker` is a `Dropdown` with a button and a list.

`Picker` opens a list. The closed control shows the selected item, or `Title` when `SelectedIndex` is -1. `TextColor` colors the selected value. The empty prompt stays muted. `TitleColor` is a CSS color for that prompt. The selected value keeps `TextColor`. Unset keeps the muted foreground. A value that is not a CSS color is rejected. `FontFamily`, `FontSize`, `FontAttributes`, and `CharacterSpacing` style the field. There is no `TextTransform`. `HorizontalTextAlignment` and `VerticalTextAlignment` are `Start`, `Center`, or `End`. Unset keeps the text at the start horizontally and centered vertically. The field is wide enough for its items. The list is at least as wide as the field. Each option fills the list. `ItemTemplate` draws each item. Leave it unset and the item text is shown. It opens above the field when more room is there. `ItemsSource` lists the choices. `SelectedIndex` is the choice, and -1 means none. `OnSelectedIndexChanged` reports the next index, and the parent updates `SelectedIndex`. Escape and a click outside close the list. An index below -1, or past the last item, is rejected. `IsEnabled` false disables it.

```razor
<Dropdown HStart>
    <Trigger Context="menu">
        <Button Text="Note" OnClicked="@(_ => menu.Toggle())" />
    </Trigger>
    <ChildContent>
        <Label Text="Any content." />
    </ChildContent>
</Dropdown>
```

```razor
<Picker Title="Color" ItemsSource="@colors" SelectedIndex="@index" OnSelectedIndexChanged="Choose" />

<Picker Title="Photo" ItemsSource="@photos" SelectedIndex="@photo" OnSelectedIndexChanged="ChoosePhoto" HStart>
    <ItemTemplate Context="photo">
        <span class="inline-flex items-center gap-[var(--spacing-sm)]">
            <Image Source="@photo" Alt="@PhotoName(photo)" Width="2rem" Height="2rem" />
            <span>@PhotoName(photo)</span>
        </span>
    </ItemTemplate>
</Picker>
```

`Calendar` shows a month. `Date` is the selected day. Null means none. `MinimumDate` and `MaximumDate` are the optional bounds. `OnDateSelected` reports the next day, and the parent updates `Date`. The same day does not report again. Days outside the bounds are disabled. `MinimumDate` after `MaximumDate` is rejected. The selected day uses the primary color. Today stays distinct. `IsEnabled` false marks it inert.

```razor
<Calendar Date="@day" OnDateSelected="Choose" />
```

`DatePicker` opens a `Calendar`. The closed control shows the selected day, or a prompt when `Date` is null. `TextColor` colors the selected day. The empty prompt stays muted. `FontFamily`, `FontSize`, `FontAttributes`, and `CharacterSpacing` style the field. There is no `TextTransform`. `Date`, `MinimumDate`, `MaximumDate`, and `OnDateSelected` match `Calendar`. Choosing an allowed day reports `OnDateSelected` and closes the dropdown. A day outside the bounds is shown at the nearest end. `MinimumDate` after `MaximumDate` is rejected. The component formats the day. It opens above the field when more room is there. `IsEnabled` false disables it.

```razor
<DatePicker Date="@day" OnDateSelected="Choose" />
```

`TimePicker` is a native time input. `Time` is the time of day. Null means none. `OnTimeSelected` reports the next time, and the parent updates `Time`. A time outside the day is rejected. The browser formats the time. `TextColor`, `FontFamily`, `FontSize`, `FontAttributes`, and `CharacterSpacing` style the time. There is no `TextTransform`. `IsEnabled` false disables it.

```razor
<TimePicker Time="@clock" OnTimeSelected="Choose" />
```

`ActivityIndicator` is a spinner. `IsRunning` shows it. It is hidden when it is not running. `Color` is a CSS color, and the default reads the theme primary. The role is `status`. `IsEnabled` false marks it inert.

```razor
<ActivityIndicator IsRunning="@busy" />
```

`ProgressBar` shows `Progress`, a fraction from 0 to 1. A value outside that range is rejected. The track reads the theme muted color. The fill reads the theme primary. `ProgressColor` paints the fill. Unset keeps primary. The track stays muted. A value that is not a CSS color is rejected. The role is `progressbar`. `IsEnabled` false marks it inert.

```razor
<ProgressBar Progress="@fraction" />
```

`Dialog` is an overlay. It does not inherit `View`. `Open` shows it. `Title` is the heading. `OnDismiss` runs when the backdrop is clicked or Escape is pressed, and the parent updates `Open`. Focus stays inside while it is open. Child content is the body.

```razor
<Dialog Open="@open" Title="Save changes" OnDismiss="Dismiss">
    <Button Text="Close" OnClicked="Close" />
</Dialog>
```

```razor
<Grid Columns="* * *" RowSpacing="GridSpacing.Md" ColumnSpacing="GridSpacing.Md">
    <BoxView GridColumnSpan="2">One</BoxView>
    <BoxView>Two</BoxView>
    <BoxView GridColumn="0" GridRow="1" GridColumnSpan="3">Three</BoxView>
</Grid>

<Grid Columns="*,2*,Auto" Rows="Auto,*" Padding="LayoutSpacing.Md">
    <BoxView Height="2.5rem" />
    <BoxView Color="BoxColor.Muted" Width="4rem" Height="2.5rem" />
    <BoxView Fill="linear-gradient(90deg, #6d28d9, #dc2626)" Radius="60,20,20,60" Width="8rem" Height="2.5rem" />
</Grid>
```

`AppTheme.Default` writes HSL channels such as `--primary: 221 83% 53%`. A component reads them with Tailwind, for example `bg-[hsl(var(--primary))]`.

## Build

Warnings fail the library and the test project. The sample is not a gate.

```bash
dotnet test tests/ReactorStack.Tests/ReactorStack.Tests.csproj -c Release --nologo
dotnet build samples/ReactorStack.Web/ReactorStack.Web.csproj -c Release --nologo
```

## License

MIT. See [LICENSE](LICENSE).
