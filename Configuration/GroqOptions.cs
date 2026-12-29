namespace sortIT.Configuration
{
    public class GroqOptions
    {
        public string ApiKey { get; set; } = string.Empty;

        public string Model { get; set; } = "openai/gpt-oss-20b";
    }
}
