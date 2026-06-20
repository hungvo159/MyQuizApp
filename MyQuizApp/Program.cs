using System;
using System.Collections.Generic;

class Program 
{
    static void Main(string[] args) 
    {
        var bank = new QuestionBank<IQuestion>();

        bank.Add(new MultipleChoiceQuestion("Tu khoa nao dung de khai bao class trong C#?", new List<string> { "struct", "class", "object", "method" }, 2));
        bank.Add(new TrueFalseQuestion("C# la ngon ngu lap trinh huong doi tuong?", true));
        bank.Add(new MultipleChoiceQuestion("Kieu du lieu nao sau day la Value Type?", new List<string> { "string", "class", "int", "interface" }, 3));
        bank.Add(new TrueFalseQuestion("Mot class trong C# co the ke thua tu nhieu class khac cung luc?", false));
        bank.Add(new MultipleChoiceQuestion("Tu khoa nao dung de ngan mot class bi ke thua?", new List<string> { "static", "sealed", "const", "readonly" }, 2));
        bank.Add(new MultipleChoiceQuestion("Interface trong C# co the chua fields (bien) khong?", new List<string> { "Co", "Khong" }, 2));
        bank.Add(new TrueFalseQuestion("Phuong thuc static co the goi truc tiep ma khong can khoi tao doi tuong?", true));
        bank.Add(new MultipleChoiceQuestion("Collection nao sau day luu tru du lieu theo cap Key-Value?", new List<string> { "List", "Queue", "Dictionary", "Stack" }, 3));
        bank.Add(new TrueFalseQuestion("Tu khoa 'virtual' dung de cho phep phuong thuc bi ghi de (override) o class con?", true));
        bank.Add(new MultipleChoiceQuestion("Trong C#, phuong thuc khoi tao (constructor) co kieu tra ve la gi?", new List<string> { "void", "int", "string", "Khong co kieu tra ve" }, 4));

        Quiz myQuiz = new Quiz(bank);
        myQuiz.Start();
    }
}
