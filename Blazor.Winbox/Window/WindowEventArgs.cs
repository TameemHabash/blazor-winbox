namespace BlazorWinbox;

/// <summary>
/// Data for <see cref="IWindowHandle.Moved"/>, reporting the position WinBox moved the window to.
/// </summary>
public sealed class WindowMovedEventArgs : EventArgs
{
    internal WindowMovedEventArgs(double x, double y)
    {
        X = x;
        Y = y;
    }

    /// <summary>Distance in pixels between the left viewport edge and the window.</summary>
    public double X { get; }

    /// <summary>Distance in pixels between the top viewport edge and the window.</summary>
    public double Y { get; }
}

/// <summary>
/// Data for <see cref="IWindowHandle.Resized"/>, reporting the size WinBox resized the window to.
/// </summary>
public sealed class WindowResizedEventArgs : EventArgs
{
    internal WindowResizedEventArgs(double width, double height)
    {
        Width = width;
        Height = height;
    }

    /// <summary>The new window width in pixels.</summary>
    public double Width { get; }

    /// <summary>The new window height in pixels.</summary>
    public double Height { get; }
}

/// <summary>
/// Data for <see cref="IWindowHandle.Closed"/>, carrying the result the window was closed with.
/// </summary>
public sealed class WindowClosedEventArgs : EventArgs
{
    internal WindowClosedEventArgs(WindowResult result)
    {
        Result = result;
    }

    /// <summary>
    /// The result the window produced. Cancelled when the user closed the window through the
    /// toolbar rather than through application code.
    /// </summary>
    public WindowResult Result { get; }
}
