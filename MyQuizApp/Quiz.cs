using System;
using System.Collections.Generic;
using System.Linq;

public class Quiz 
{
    
    private QuestionBank<IQuestion> _questionBank;
    private List<AnswerRecord> _records = new List<AnswerRecord>();

    public Quiz(QuestionBank<IQuestion> questionBank) 
    {
        _questionBank = questionBank;
    }

    public void Start() 
    {
        Console.WriteLine("===== QUIZ CONSOLE APP =====");
        var questions = _questionBank.GetAll();
        int score = 0;

        for (int i = 0; i < questions.Count; i++) 
        {
            var q = questions[i];
            int qNum = i + 1;
            
            // xử lí đa hình qua iquestion
            q.DisplayQuestion(qNum);
            bool isCorrect = q.AskAndCheck(out string userAns, out string correctAns);
            
            if (isCorrect) score++;

            _records.Add(new AnswerRecord {
                QuestionNumber = qNum,
                QuestionText = q.GetQuestionText(),
                UserAnswer = userAns,
                CorrectAnswer = correctAns,
                IsCorrect = isCorrect
            });
        }

        ShowResults(score, questions.Count);
    }

    private void ShowResults(int score, int total) 
    {
        Console.WriteLine("\n===== KET QUA =====");
        Console.WriteLine($"Tong so cau: {total}");
        Console.WriteLine($"So cau dung: {score}");
        Console.WriteLine($"So cau sai: {total - score}");
        Console.WriteLine($"Diem cuoi cung: {score}/{total}");

        // Xếp loại (Câu 5)
        double percentage = (double)score / total * 100;
        string rank = percentage >= 80 ? "Gioi" :
                      percentage >= 65 ? "Kha" :
                      percentage >= 50 ? "Trung binh" : "Can co gang";
        Console.WriteLine($"Xep loai: {rank}\n");

        ShowLast3WrongAnswers();
        ShowLongestCorrectStreak();
    }

    private void ShowLast3WrongAnswers() 
    {
        // hiển thị 3 câu sai gần nhất
        var wrongAnswers = _records.Where(r => !r.IsCorrect).TakeLast(3).ToList();
        if (wrongAnswers.Count > 0) 
        {
            Console.WriteLine($"{wrongAnswers.Count} cau sai gan nhat:");
            foreach (var r in wrongAnswers) 
            {
                Console.WriteLine($"Cau {r.QuestionNumber}: {r.QuestionText}");
                Console.WriteLine($"  Ban chon: {r.UserAnswer} | Dap an dung: {r.CorrectAnswer}");
            }
        }
    }

    private void ShowLongestCorrectStreak() 
    {
        // tìm các câu đúng dài nhất
        int maxStreak = 0, currentStreak = 0;
        int maxStart = 0, maxEnd = 0, currentStart = 0;

        for (int i = 0; i < _records.Count; i++) 
        {
            if (_records[i].IsCorrect) 
            {
                if (currentStreak == 0) currentStart = _records[i].QuestionNumber;
                currentStreak++;
                if (currentStreak > maxStreak) 
                {
                    maxStreak = currentStreak;
                    maxStart = currentStart;
                    maxEnd = _records[i].QuestionNumber;
                }
            } 
            else 
            {
                currentStreak = 0;
            }
        }

        if (maxStreak > 0) 
        {
            Console.WriteLine($"\nDoan dung lien tiep dai nhat tu cau {maxStart} den cau {maxEnd}, tong cong {maxStreak} cau.");
        } 
        else 
        {
            Console.WriteLine("\nKhong co cau nao dung.");
        }
    }
}