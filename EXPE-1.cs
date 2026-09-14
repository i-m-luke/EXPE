// Rnm projekty grid na ListView? GridView?

// BindableInput.cs

@typeparam TSource
@typeparam TBindingValue

// Validated bude zobrazovat error a warning podle Validity (jako dnes dělá property grid). Bude obalovat i BindableSelection
<Validated>
  <input ... /> // proos inputu budu exportovane BindableInputem
</Validated>

@code {
    [Parameter]
    [EditorRequired]
    public TSource Source { get; set; }
    
    [Parameter]
    [EditorRequired]
    public Expression<TSource, TBindingValue> Binding { get; set; }
    
    [Parameter]
    public Action<TBindingValue>? OnInput { get; set; }
   
    [Parameter]
    public IValidator<TSource>? Validator { get; set; }
    
    private Validity Validity { get; set; } = Validity.Valid;
    
    private void ExecuteOnInput(TBindingValue value)
    {
        // TODO : Check value changed?
        // TODO : vykoná se jenom jednou za konstrukci komponenty
        if (((MemberExpression)Binding.Body).Member is not PropertyInfo propertyInfo)
        {
            throw new InvalidOperationException("Unable to get property info from setter expression.");
        }
        var sourceType = typeof(sourceType)
        if (propertyInfo.DeclaringType != targetType)
        {
            throw new InvalidOperationException($"Property '{propertyInfo.DeclaringType}' " +
                                                $"doesn't match the target type '{targetType}' object");
        }

        var propertyName = propertyInfo.Name;
        if (targetType.GetProperty(propertyName) is null)
        {
            throw new InvalidOperationException($"Unable to get property '{propertyName}' from type '{targetType}'.");
        }
        
        propertyInfo.SetValue(Source, value);
        
        if (Validator is not null)
        {
            this.Validity = Validator?.Validate(Binding, value);
        }
        
        this.OnInput?.Invoke(value);
    }
}

// ...

Validator<TValidated> : IValidator<TValidated>
{
    public ConcurrentDictionary<string, Func<object, Validity>> propertyValidators = []; 
    
    Validity Validate(Expression<TValidated, TValue> ..., TValue value)
    {
        // ... POUŽÍT propertyValidators a zvalidovat hodnotu 
    }
    
    public static Validator Create()
        => new<TValidated>();
        
    public Validator With(Expression<TValidated, TValue> propertyExpression, Func<TValue, Validity> validator)
    {
        // TODO: Získá z property name z expression 
        var propertyName = ...;
        
        propertyValidators.AddOrUpdate(
            propertyName, ...);
    }
}
