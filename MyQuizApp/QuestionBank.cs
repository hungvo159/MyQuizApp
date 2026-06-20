using System.Collections.Generic;
public class QuestionBank<T> where T : IQuestion 
{
    private List<T> _questions = new List<T>();

    public void Add(T question) 
    {
        _questions.Add(question);
    }

    public List<T> GetAll() 
    {
        return _questions;
    }
}