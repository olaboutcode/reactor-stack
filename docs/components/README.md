# Components

Each component is a small Razor file under `src/ReactorStack`. The folder is the namespace. A component declares the parameters it adds. Shared parameters stay on [View, Layout, and InputView](../primitives.md).

Layouts arrange children. Controls draw a box, a field, or a choice. Overlays sit above the page.

- [Layouts](layouts.md) covers `VStack`, `HStack`, `Grid`, `ScrollView`, `FlexLayout`, `AbsoluteLayout`, `CollectionView`, `CarouselView`, and `Border`.
- [Controls](controls.md) covers the buttons, text, images, choices, and status views.
- [Overlays](overlays.md) covers `Dialog`.

`BoxView` is the colored rectangle used throughout the sample. It is documented with the [controls](controls.md).
