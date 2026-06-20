using System;
using System.Collections.Generic;

public class MultipleChoiceQuestion : IQuestion 
{
    private string _questionText;
    private List<string> _options;
    private int _correctIndex; 

    public MultipleChoiceQuestion(string questionText, List<string> options, int correctIndex) 
    {
        _questionText = questionText;
        _options = options;
        _correctIndex = correctIndex;
    }
    //Tra ve noi dung cau hoi
    public string GetQuestionText() => _questionText;

    public void DisplayQuestion(int questionNumber) 
    {
        Console.WriteLine($"\nCau {questionNumber}: {_questionText}");
        for (int i = 0; i < _options.Count; i++) 
        {
            Console.WriteLine($"{i + 1}. {_options[i]}");
        }
    }
//Ham check 
    public bool AskAndCheck(out string userAnswer, out string correctAnswer) 
    {
        correctAnswer = _options[_correctIndex - 1];
        int choice = 0;
        
        while (true) 
        {
            Console.Write("Nhap lua chon cua ban: ");
            string input = Console.ReadLine();
            
            //Kiem tra nhap lieu 
            if (int.TryParse(input, out choice)) 
            {
                if (choice >= 1 && choice <= _options.Count) 
                {
                    userAnswer = _options[choice - 1];
                    break;
                }
                Console.WriteLine("Lua chon nam ngoai pham vi. Vui long nhap lai.");
            } 
            else 
            {
                Console.WriteLine("Gia tri khong hop le. Vui long nhap lai.");
            }
        }

        bool isCorrect = (choice == _correctIndex);
        Console.WriteLine($"Ket qua: {(isCorrect ? "Dung!" : "Sai!")}");
        return isCorrect;
    }
}