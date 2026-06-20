using System;

public class TrueFalseQuestion : IQuestion 
{
    private string _questionText;
    private bool _isTrue;

    public TrueFalseQuestion(string questionText, bool isTrue) 
    {
        _questionText = questionText;
        _isTrue = isTrue;
    }

    public string GetQuestionText() => _questionText;

    public void DisplayQuestion(int questionNumber) 
    {
        Console.WriteLine($"\nCau {questionNumber}: {_questionText} (Y/N)");
    }

    public bool AskAndCheck(out string userAnswer, out string correctAnswer) 
    {
        correctAnswer = _isTrue ? "Y" : "N";
        string input = "";
        
        while (true) 
        {
            Console.Write("Nhap lua chon cua ban (Y/N): ");
            input = Console.ReadLine()?.Trim().ToUpper();
            
            // Kiem tra nhap lieu (Câu 4)
            if (input == "Y" || input == "N") 
            {
                userAnswer = input;
                break;
            }
            Console.WriteLine("Gia tri khong hop le. Vui long chi nhap Y hoac N.");
        }

        bool isCorrect = (input == "Y" && _isTrue) || (input == "N" && !_isTrue);
        Console.WriteLine($"Ket qua: {(isCorrect ? "Dung!" : "Sai!")}");
        return isCorrect;
    }
}