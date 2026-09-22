namespace BlazorWinbox;

/// <summary>
/// The value a window produced when it closed.
/// </summary>
/// <example>
/// <code>
/// // inside the hosted component
/// await WindowInstance.Window.CloseAsync(WindowResult.Ok(_selectedCustomer));
///
/// // at the call site
/// WindowResult result = await WindowManager.OpenAndWaitAsync&lt;CustomerPicker&gt;();
///
/// if (!result.Cancelled)
/// {
///     Use(result.GetData&lt;Customer&gt;());
/// }
/// </code>
/// </example>
public class WindowResult
{
    /// <summary>The value the window returned, or <see langword="null"/> when it was cancelled.</summary>
    public object Data { get; }

    /// <summary>The type passed to <see cref="Ok{T}(T, Type)"/>, if any.</summary>
    public Type DataType { get; }

    /// <summary>
    /// Whether the window was cancelled rather than confirmed. A window closed by the user through
    /// the toolbar always produces a cancelled result.
    /// </summary>
    public bool Cancelled { get; }

    /// <summary>Creates a result.</summary>
    /// <param name="data">The value the window returned.</param>
    /// <param name="resultType">The type of the returned value.</param>
    /// <param name="cancelled">Whether the window was cancelled.</param>
    protected internal WindowResult(object data, Type resultType, bool cancelled)
    {
        Data = data;
        DataType = resultType;
        Cancelled = cancelled;
    }

    /// <summary>Creates a successful result.</summary>
    /// <typeparam name="T">The type of the returned value.</typeparam>
    /// <param name="result">The value the window returned.</param>
    /// <returns>A result that is not cancelled.</returns>
    public static WindowResult Ok<T>(T result) => Ok(result, typeof(T));

    /// <summary>Creates a successful result and records the type it was produced for.</summary>
    /// <typeparam name="T">The type of the returned value.</typeparam>
    /// <param name="result">The value the window returned.</param>
    /// <param name="windowType">The type recorded in <see cref="DataType"/>.</param>
    /// <returns>A result that is not cancelled.</returns>
    public static WindowResult Ok<T>(T result, Type windowType) => new(result, windowType, false);

    /// <summary>Creates a cancelled result carrying no data.</summary>
    /// <returns>A cancelled result.</returns>
    public static WindowResult Cancel() => new(default, typeof(object), true);

    /// <summary>
    /// Reads <see cref="Data"/> as <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The expected type of the returned value.</typeparam>
    /// <returns>
    /// The value, or <see langword="default"/> when the window was cancelled or returned something
    /// that is not a <typeparamref name="T"/>.
    /// </returns>
    public T GetData<T>() => Data is T xData ? xData : default;
}
