# Controls

Controls inherit `View` unless a section says otherwise. Shared parameters are in [Primitives](../primitives.md). `IsEnabled` false disables a button, a field, a checkbox, a switch, a radio button, a slider, a stepper, a picker, a date picker, and a time picker. It marks `BoxView`, `Label`, `Image`, `WebView`, `Calendar`, `ActivityIndicator`, and `ProgressBar` inert. It keeps a `Dropdown` closed.

## BoxView

`ReactorStack.Controls.BoxView`. A colored rectangle. The default size is 40 by 40 when that axis is not fill.

`Color` is `Primary`, `Muted`, or `Foreground`. `Fill` is a CSS color or gradient and replaces `Color`. `CornerRadius` is `None`, `Sm`, `Md`, `Lg`, or `Full`. `Radius` is one length, or four lengths for the top-left, top-right, bottom-left, and bottom-right. A number is pixels. `Radius` replaces `CornerRadius`. Child content is drawn inside the box.

```razor
<BoxView HCenter CornerRadius="BoxRadius.Md" Width="4rem" Height="2.5rem" />
<BoxView Fill="linear-gradient(90deg, #6d28d9, #dc2626)" Radius="60,20,20,60" Width="8rem" Height="2.5rem" />
```

Sample: `/stack`.

## Button

`ReactorStack.Controls.Button`. A button. `Text` is the label. Child content is the label when `Text` is unset. `OnClicked` runs on click.

The theme paints the button. `TextColor` replaces the primary foreground, and the fill stays primary. `FontFamily`, `FontSize`, `FontAttributes`, `CharacterSpacing`, and `TextTransform` style the label.

`CornerRadius` is a number of pixels. Unset keeps `--radius`. `BorderWidth` is a number of pixels. Unset draws no border. When `BorderWidth` is set and `BorderColor` is unset, the border reads `--border`. `BorderColor` is a CSS color. `Padding` is a `LayoutSpacing` step on every side. Unset keeps the theme inset. A negative radius or width, a value that is not finite, or a border color that is not a CSS color is rejected.

```razor
<Button Text="Save" OnClicked="Save" />
```

Sample: `/button`.

## ImageButton

`ReactorStack.Controls.ImageButton`. A button that shows `Source`, a URL. `Alt` is required and is the accessible name. A missing `Alt` is rejected. `Aspect` matches `Image`. `OnClicked` runs on click.

`CornerRadius` is a number of pixels. Unset keeps square corners. `BorderWidth` is a number of pixels. Unset draws no border. When `BorderWidth` is set and `BorderColor` is unset, the border reads `--border`. `BorderColor` is a CSS color. `Padding` is a `LayoutSpacing` step. Unset keeps no inset. A negative radius or width, a value that is not finite, or a border color that is not a CSS color is rejected.

```razor
<ImageButton Source="mark.svg" Alt="Mark" OnClicked="Open" />
```

Sample: `/imagebutton`.

## Label

`ReactorStack.Controls.Label`. Shows `Text`. The default element is a paragraph. `Heading` from 1 to 6 renders `h1` through `h6`. A level outside that range is rejected. Leave `Heading` unset and the label stays a paragraph.

The color reads `--foreground`. `TextColor` replaces it. `FontFamily`, `FontSize`, `FontAttributes`, `CharacterSpacing`, and `TextTransform` style the text. A heading keeps its weight when `FontSize` is set.

`TextDecorations` is `None`, `Underline`, `Strikethrough`, or both. `LineHeight` is a multiplier of the font size. A value that is not greater than 0, or a value that is not finite, is rejected. `Padding` is a `LayoutSpacing` step on every side. `HorizontalTextAlignment` and `VerticalTextAlignment` are `Start`, `Center`, or `End`. Unset keeps the text at the start.

```razor
<Label Text="Hello" />
<Label Heading="1" Text="Title" />
```

Sample: `/label`.

## Entry

`ReactorStack.Controls.Entry`. A single-line field. `Text`, `Placeholder`, `MaxLength`, `IsReadOnly`, `TextChanged`, `OnTextChanged`, and the text style come from `InputView`. `@bind-Text` writes the text through `TextChanged`. The field does not assign `Text`.

`HorizontalTextAlignment` and `VerticalTextAlignment` are `Start`, `Center`, or `End`. Unset keeps the text at the start horizontally and centered vertically. `IsPassword` hides the text. `OnCompleted` runs when Enter is pressed.

```razor
<Entry @bind-Text="name" Placeholder="Name" OnCompleted="Save" />
```

Sample: `/entry`.

## Editor

`ReactorStack.Controls.Editor`. A multi-line field. The `InputView` members match `Entry`. `@bind-Text` writes the text through `TextChanged`.

`HorizontalTextAlignment` and `VerticalTextAlignment` are `Start`, `Center`, or `End`. Unset keeps the text at the start. `AutoSize` is `Disabled` or `TextChanges`. `Disabled` keeps the height and scrolls. `TextChanges` grows and shrinks with the text. `OnCompleted` runs on Ctrl+Enter or Command+Enter. Enter adds a line.

```razor
<Editor @bind-Text="note" Placeholder="Note" AutoSize="EditorAutoSize.TextChanges" OnCompleted="Save" />
```

Sample: `/editor`.

## SearchBar

`ReactorStack.Controls.SearchBar`. A search field. The `InputView` members match `Entry`. `@bind-Text` writes the text through `TextChanged`.

`HorizontalTextAlignment` and `VerticalTextAlignment` are `Start`, `Center`, or `End`. Unset keeps the text at the start horizontally and centered vertically. `OnSearchButtonPressed` runs when Enter is pressed.

```razor
<SearchBar @bind-Text="query" Placeholder="Search" OnSearchButtonPressed="Search" />
```

Sample: `/searchbar`.

## Image

`ReactorStack.Controls.Image`. Shows `Source`, a URL. `Alt` is required and is the accessible name. A missing `Alt` is rejected.

`Aspect` defaults to `AspectFit`, which contains the image. `AspectFill` covers the box. `Fill` stretches the image. `Center` keeps the image at its own size.

```razor
<Image Source="mark.svg" Alt="Mark" Aspect="Aspect.AspectFill" Width="12rem" Height="8rem" />
```

Sample: `/image`.

## WebView

`ReactorStack.Controls.WebView`. Shows `Source`, a URL, in an iframe. `OnNavigated` reports that URL when the frame loads. A blank source omits the address. The frame title is the URL.

```razor
<WebView Source="@page" OnNavigated="Visit" />
```

Sample: `/webview`.

## CheckBox

`ReactorStack.Controls.CheckBox`. A checkbox. `IsChecked` is the state. `OnCheckedChanged` reports the next value, and the parent updates `IsChecked`. `Text` is the optional label.

The box is 1.125rem. Checked, it is primary with a check. `Color` paints the checked box and its border. The check stays on the primary foreground. Unset keeps primary. A value that is not a CSS color is rejected.

```razor
<CheckBox Text="Agree" IsChecked="@agree" OnCheckedChanged="Agree" />
```

Sample: `/checkbox`.

## Switch

`ReactorStack.Controls.Switch`. A switch. `IsToggled` is the state. `OnToggled` reports the next value, and the parent updates `IsToggled`. `Text` is the optional label. The role is `switch`.

`OnColor` is the track when on. Unset keeps primary. `OffColor` is the track when off. Unset keeps muted. `ThumbColor` is the knob. Unset keeps the theme background. A value that is not a CSS color is rejected.

```razor
<Switch Text="Agree" IsToggled="@agree" OnToggled="Agree" />
```

Sample: `/switch`.

## RadioButton

`ReactorStack.Controls.RadioButton`. A native radio button. `GroupName` forms the group. Buttons that share a name select as one group. `Value` is the option. `IsChecked` is the state. `OnCheckedChanged` reports the next value, and the parent updates `IsChecked`. `Content` is the optional label.

`TextColor` colors `Content`. `FontFamily`, `FontSize`, `FontAttributes`, `CharacterSpacing`, and `TextTransform` style it. The theme paints the button.

```razor
<RadioButton GroupName="color" Value="red" Content="Red" IsChecked="@(_color == "red")" OnCheckedChanged="@(value => Choose("red", value))" />
```

Sample: `/radiobutton`.

## Slider

`ReactorStack.Controls.Slider`. A native range. `Minimum` defaults to 0. `Maximum` defaults to 1. `Value` is the position. `OnValueChanged` reports the next value, and the parent updates `Value`. A value outside the range is shown at the nearest end. `Minimum` above `Maximum`, or a value that is not finite, is rejected.

`MinimumTrackColor` is the filled part. Unset keeps primary. `MaximumTrackColor` is the empty part. Unset keeps muted. `ThumbColor` is the knob. Unset keeps the theme background. `ThumbImageSource` is a URL drawn on the knob. Unset keeps the circle. A track or thumb color that is not a CSS color is rejected. A thumb image that is not a URL is rejected.

```razor
<Slider Value="@level" OnValueChanged="Level" />
```

Sample: `/slider`.

## Stepper

`ReactorStack.Controls.Stepper`. Steps `Value` by `Increment`. `Minimum` defaults to 0. `Maximum` defaults to 100. `Increment` defaults to 1. `OnValueChanged` reports the next value, and the parent updates `Value`. A value outside the range is shown at the nearest end. `Minimum` above `Maximum`, a value that is not finite, or an increment that is not greater than 0 is rejected. Two buttons step the value. `IsEnabled` false disables both.

```razor
<Stepper Value="@count" OnValueChanged="Change" />
```

Sample: `/stepper`.

## Dropdown

`ReactorStack.Controls.Dropdown`. A trigger and a dropped view. Both can be any content. The panel is at least as wide as the trigger, paints above the controls after it, and opens above the trigger when more room is there. `FitContent` sizes the panel to its content. Escape and a click outside close it. `IsEnabled` false keeps it closed.

`Trigger` and `ChildContent` receive a `DropdownContext`. `IsOpen` is true while the panel is open. `Enabled` follows `IsEnabled`. `Toggle`, `Open`, and `Close` change the panel. `PanelId` is the id of the open panel.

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

Sample: `/dropdown`.

## Picker

`ReactorStack.Controls.Picker`. Opens a list. The closed control shows the selected item, or `Title` when `SelectedIndex` is -1. `ItemsSource` lists the choices. `SelectedIndex` is the choice, and -1 means none. `OnSelectedIndexChanged` reports the next index, and the parent updates `SelectedIndex`. An index below -1, or past the last item, is rejected.

`TextColor` colors the selected value. The empty prompt stays muted. `TitleColor` colors that prompt. Unset keeps the muted foreground. `FontFamily`, `FontSize`, `FontAttributes`, and `CharacterSpacing` style the field. There is no `TextTransform`. `HorizontalTextAlignment` and `VerticalTextAlignment` are `Start`, `Center`, or `End`. Unset keeps the text at the start horizontally and centered vertically.

The field is wide enough for its items. The list is at least as wide as the field. Each option fills the list. `ItemTemplate` draws each item. Leave it unset and the item text is shown. The list opens above the field when more room is there. Escape and a click outside close it.

`Picker` is a `Dropdown` with a button and a list.

```razor
<Picker Title="Color" ItemsSource="@colors" SelectedIndex="@index" OnSelectedIndexChanged="Choose" />

<Picker Title="Photo" ItemsSource="@photos" SelectedIndex="@photo" OnSelectedIndexChanged="ChoosePhoto">
    <ItemTemplate Context="photo">
        <Label Text="@photo" />
    </ItemTemplate>
</Picker>
```

Sample: `/picker`.

## Calendar

`ReactorStack.Controls.Calendar`. Shows a month. `Date` is the selected day. Null means none. `MinimumDate` and `MaximumDate` are optional bounds. `OnDateSelected` reports the next day, and the parent updates `Date`. The same day does not report again. Days outside the bounds are disabled. `MinimumDate` after `MaximumDate` is rejected. The selected day uses the primary color. Today stays distinct.

```razor
<Calendar Date="@day" OnDateSelected="Choose" />
```

Sample: `/calendar`.

## DatePicker

`ReactorStack.Controls.DatePicker`. Opens a `Calendar`. The closed control shows the selected day, or a prompt when `Date` is null. `Date`, `MinimumDate`, `MaximumDate`, and `OnDateSelected` match `Calendar`. Choosing an allowed day reports `OnDateSelected` and closes the dropdown. A day outside the bounds is shown at the nearest end. `MinimumDate` after `MaximumDate` is rejected. The component formats the day. It opens above the field when more room is there.

`TextColor` colors the selected day. The empty prompt stays muted. `FontFamily`, `FontSize`, `FontAttributes`, and `CharacterSpacing` style the field. There is no `TextTransform`.

```razor
<DatePicker Date="@day" OnDateSelected="Choose" />
```

Sample: `/datepicker`.

## TimePicker

`ReactorStack.Controls.TimePicker`. A native time input. `Time` is the time of day. Null means none. `OnTimeSelected` reports the next time, and the parent updates `Time`. A time outside the day is rejected. The browser formats the time.

`TextColor`, `FontFamily`, `FontSize`, `FontAttributes`, and `CharacterSpacing` style the time. There is no `TextTransform`.

```razor
<TimePicker Time="@clock" OnTimeSelected="Choose" />
```

Sample: `/timepicker`.

## ActivityIndicator

`ReactorStack.Controls.ActivityIndicator`. A spinner. `IsRunning` shows it. It is hidden when it is not running. `Color` is a CSS color, and the default reads `--primary`. A value that is not a CSS color is rejected. The role is `status`.

```razor
<ActivityIndicator IsRunning="@busy" />
```

Sample: `/activityindicator`.

## ProgressBar

`ReactorStack.Controls.ProgressBar`. Shows `Progress`, a fraction from 0 to 1. A value outside that range is rejected. The track reads `--muted`. The fill reads `--primary`. `ProgressColor` paints the fill. Unset keeps primary. The track stays muted. A value that is not a CSS color is rejected. The role is `progressbar`.

```razor
<ProgressBar Progress="@fraction" />
```

Sample: `/progressbar`.
