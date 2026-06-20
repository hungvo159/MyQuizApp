public class AnswerRecord 
{
    public int QuestionNumber { get; set; }
    public string QuestionText { get; set; }
    public string UserAnswer { get; set; }
    public string CorrectAnswer { get; set; }
    public bool IsCorrect { get; set; }
}