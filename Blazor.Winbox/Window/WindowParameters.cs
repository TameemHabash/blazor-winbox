using System.Collections;

namespace BlazorWinbox;

/// <summary>
/// The parameters passed to the component hosted in a window, keyed by parameter name.
/// </summary>
/// <remarks>
/// Names must match the component's <c>[Parameter]</c> properties exactly; use <c>nameof</c> to
/// keep them in sync. Values are passed straight to the render tree, so a wrong type surfaces as
/// an <see cref="InvalidOperationException"/> when the component renders.
/// </remarks>
/// <example>
/// <code>
/// var parameters = new WindowParameters
/// {
///     { nameof(CustomerWindow.CustomerId), 42 },
///     { nameof(CustomerWindow.ReadOnly), true }
/// };
///
/// await WindowManager.OpenAsync&lt;CustomerWindow&gt;("Customer", parameters);
/// </code>
/// </example>
public class WindowParameters : IEnumerable<KeyValuePair<string, object>>
{
    internal Dictionary<string, object> _parameters;

    /// <summary>Creates an empty parameter set.</summary>
    public WindowParameters()
    {
        _parameters = new Dictionary<string, object>();
    }

    /// <summary>Adds a parameter, replacing any value already stored under that name.</summary>
    /// <param name="parameterName">The component parameter name.</param>
    /// <param name="value">The value to pass.</param>
    public void Add(string parameterName, object value)
    {
        _parameters[parameterName] = value;
    }

    /// <summary>Reads a parameter.</summary>
    /// <typeparam name="T">The expected value type.</typeparam>
    /// <param name="parameterName">The component parameter name.</param>
    /// <returns>The stored value.</returns>
    /// <exception cref="KeyNotFoundException">No parameter was stored under that name.</exception>
    public T Get<T>(string parameterName)
    {
        if (_parameters.TryGetValue(parameterName, out var value))
        {
            return (T)value;
        }

        throw new KeyNotFoundException($"{parameterName} does not exist in Window parameters");
    }

    /// <summary>Reads a parameter, returning <see langword="default"/> when it is absent.</summary>
    /// <typeparam name="T">The expected value type.</typeparam>
    /// <param name="parameterName">The component parameter name.</param>
    /// <returns>The stored value, or <see langword="default"/>.</returns>
    public T TryGet<T>(string parameterName)
    {
        if (_parameters.TryGetValue(parameterName, out var value))
        {
            return (T)value;
        }

        return default;
    }

    /// <summary>Removes a parameter.</summary>
    /// <param name="parameterName">The component parameter name.</param>
    /// <returns><see langword="true"/> when a parameter was removed.</returns>
    public bool Remove(string parameterName) => _parameters.Remove(parameterName);

    /// <summary>The number of parameters stored.</summary>
    public int Count =>
        _parameters.Count;

    /// <summary>Reads or writes a parameter by name.</summary>
    /// <param name="parameterName">The component parameter name.</param>
    /// <returns>The stored value.</returns>
    /// <exception cref="KeyNotFoundException">Reading a name that was never added.</exception>
    public object this[string parameterName]
    {
        get => Get<object>(parameterName);
        set => _parameters[parameterName] = value;
    }

    /// <summary>Enumerates the parameters.</summary>
    /// <returns>An enumerator over the name and value pairs.</returns>
    public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
    {
        return _parameters.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return _parameters.GetEnumerator();
    }
}
