// Rnm projekty grid na ListView? GridView?

INotifyValidityInfo: Rozšířit o IsValidityChanged

namespace TestRunner.WebApp.Shared.ViewModel;

using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using TestRunner.WebApp.Shared.Validation;

public class ObservableObject
    : CommunityToolkit.Mvvm.ComponentModel.ObservableObject,
      INotifyValidityInfo
{
    private readonly ConcurrentDictionary<string, Validity> propertyValidities = new();
    
    public event Action<bool>? IsValidChanged;

    /// <inheritdoc/>
    public bool IsValid
        => this.propertyValidities.All(x => x.Value.IsValid);

    /// <inheritdoc/>
    public Validity? GetValidity(string propertyName)
        => this.propertyValidities.TryGetValue(propertyName, out var validity)
            ? validity
            : null;

    /// <summary>
    /// Validates the specified property using the provided validator function.
    /// </summary>
    /// <typeparam name="TValue">The type of the property being validated.</typeparam>
    /// <param name="value">The value of the property being validated.</param>
    /// <param name="validator">The function used to validate the property.</param>
    /// <param name="propertyName">The name of the property to validate.</param>
    /// <returns>The validity result of the property.</returns>
    protected Validity ValidateProperty<TValue>(
        TValue value,
        Func<TValue, Validity> validator,
        [CallerMemberName] string propertyName = "")
    {
        var validity = validator(value);

        if (this.propertyValidities.TryGetValue(propertyName, out var looked) && looked == validity)
        {
            return validity;
        }
        
        var oldIsValid = this.IsValid; 
        this.propertyValidities[propertyName] = validity;
        var newIsValis = this.IsValid;
        
        if (oldIsValid != newIsValid)
        {
            this.IsValidityChanged?.Invoke(newIsValid);
        }

        // What is wrong with one value is often another value's doing, so a control showing any of
        // them is told that there is something new to read rather than only the one just looked at.
        this.OnPropertyChanged(nameof(this.IsValid));

        return validity;
    }
} 

...
<Button Command=... />

// Command param: Bude union type { ICommand | ICommand<TValue> | Action | Action<TValue>  }

ICommand 
{
    void Execute();
    bool CanExecute();
    event CanExecuteChanged;
}

...

ViewModel(IComponentAccessor accessor)
{
    public string Text
    {
        set => accessor.Text = value;
        get => accessor.Text;
    }
}