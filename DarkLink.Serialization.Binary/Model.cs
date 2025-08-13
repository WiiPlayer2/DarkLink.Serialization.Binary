namespace DarkLink.Serialization.Binary;

public record Model<T>(Func<T> Initializer);

public record ReadOnlyModel<T>;