namespace ReactorStack.Controls.Image;

/// <summary>
/// How an <see cref="Image"/> fits its box.
/// </summary>
public enum Aspect
{
    /// <summary>
    /// Scale the image until it fits inside the box. This is the default.
    /// </summary>
    AspectFit,

    /// <summary>
    /// Scale the image until it covers the box. The edges may be clipped.
    /// </summary>
    AspectFill,

    /// <summary>
    /// Stretch the image to both edges of the box.
    /// </summary>
    Fill,

    /// <summary>
    /// Keep the image at its own size and center it in the box.
    /// </summary>
    Center,
}
