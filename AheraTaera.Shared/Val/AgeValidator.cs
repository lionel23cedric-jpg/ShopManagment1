using AheraTaera.Shared;

namespace AheraTaera.Shared.Val
{
    public class AgeValidator : IValidator<int>
    {
        public IValidator<int>? Next { get; set; }

        public Result Validate(int input)
        {
            if (input < 0 || input > 120) return Result.Fail("Invalid age value.");
            return Next?.Validate(input) ?? Result.Ok();
        }
    }
}
