ViewModel(IComponentAccessor accessor)
{
    public string Text
    {
        set => accessor.Text = value;
        get => accessor.Text;
    }
}