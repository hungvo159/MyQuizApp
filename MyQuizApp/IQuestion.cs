using System;

public interface IQuestion 
{
    string GetQuestionText();
    void DisplayQuestion(int questionNumber);
    bool AskAndCheck(out string userAnswer, out string correctAnswer);
}