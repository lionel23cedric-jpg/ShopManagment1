namespace AheraTaera.Shared.Val
{
    public interface IValidator<T>
    {
        IValidator<T>? Next { get; set; }
        Result Validate(T input);
    }
}
