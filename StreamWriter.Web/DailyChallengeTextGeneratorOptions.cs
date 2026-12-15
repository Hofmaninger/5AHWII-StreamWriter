namespace StreamWriter.Web
{
    public sealed class DailyChallengeTextGeneratorOptions
    {
        public const string SectionName = "DailyChallengeTextGenerator";

        public DailyChallengeTextGeneratorConfiguration Generator { get; set; } = new();
    }

    public class DailyChallengeTextGeneratorConfiguration
    {
        public string Type { get; set; } = "Static";
        public string? Text { get; set; }
        public string[] Texts { get; set; } = [];
        public int DelaySeconds { get; set; }
        public double SpecialCharacterRatio { get; set; }
        public double FailureRatio { get; set; }
        public DailyChallengeTextGeneratorConfiguration? Inner { get; set; }

        // Validate required settings
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(Type))
                throw new OptionsValidationException("Type is required.");

            if (DelaySeconds < 0)
                throw new OptionsValidationException("DelaySeconds cannot be negative.");

            if (SpecialCharacterRatio < 0 || SpecialCharacterRatio > 1)
                throw new OptionsValidationException("SpecialCharacterRatio must be between 0 and 1.");

            Inner?.Validate();
        }
    }

    public class OptionsValidationException : Exception
    {
        public OptionsValidationException(string message) : base(message) { }
    }
}