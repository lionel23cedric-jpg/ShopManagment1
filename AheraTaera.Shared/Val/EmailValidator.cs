using System.Text.RegularExpressions;
using AheraTaera.Shared;

namespace AheraTaera.Shared.Val
{
    public class EmailValidator : IValidator<string>
    {
        public IValidator<string>? Next { get; set; }
        private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        public Result Validate(string input)
        {
            if (string.IsNullOrWhiteSpace(input) || !EmailRegex.IsMatch(input))
                return Result.Fail("Invalid email format.");
            return Next?.Validate(input) ?? Result.Ok();
        }
    }
}
