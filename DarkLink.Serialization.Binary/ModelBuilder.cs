namespace DarkLink.Serialization.Binary;

public record ModelBuilder<T>(Func<T> Initializer)
{
    public ModelBuilder<T> UseType<TInner>(Model<TInner> model) => this;

    public Model<T> Build() => new(Initializer ?? throw new ArgumentNullException());

    public ModelBuilder<T> Add<TField>(Func<T, TField> get, Func<T, TField, T> set) => this;
}

public record ReadOnlyModelBuilder<T>
{
    public ReadOnlyModelBuilder<T> UseType<TInner>(Model<TInner> model) => this;
    
    public ModelBuilder<T> WithInitializer(Func<T> initializer) => new(initializer);

    public ReadOnlyModel<T> Build()
    {
        throw new NotImplementedException();
    }
}

public static class ModelBuilder
{
    public static ReadOnlyModelBuilder<T> For<T>() => new();

    public static ModelBuilder<T> ForNew<T>()
        where T : new() => For<T>().WithInitializer(() => new());
};