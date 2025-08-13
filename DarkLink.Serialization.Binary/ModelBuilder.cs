namespace DarkLink.Serialization.Binary;

public record ModelBuilder<T>
{
    public ModelBuilder<T> UseType<TInner>(Model<TInner> model) => this;

    public Model<T> Build() => new();

    public ModelBuilder<T> WithInitializer(Func<T> initializer) => this;

    public ModelBuilder<T> Add<TField>(Func<T, TField> get, Func<T, TField, T> set) => this;
}

public static class ModelBuilder
{
    public static ModelBuilder<T> For<T>() => new();
};