public class ValidateTextUseCase
{
    public void Execute(string text, IValidateTextOutputPort outputPort)
    {
        outputPort.Present(string.IsNullOrWhiteSpace(text) ? "Text cannot be empty." : null);
    }
}
