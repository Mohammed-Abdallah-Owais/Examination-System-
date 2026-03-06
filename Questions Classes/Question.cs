using Examination_System.Answer_Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_System.Questions_Classes
{
    abstract class Question
    {
        public  string Header { get; set; }  
        public  string Body { get; set; }
        public int Marks { get; set; } 
        public AnswerList Answers { get; set; }
        public Answer CorrectAnswer { get; set; }

        public Question( string header , string body,int marks)
        {
            Header = (header != null && header != string.Empty) ? header : "No Header"; ;
            Body = (body!=null&&body!=string.Empty)?body:"No Body";
            Marks = (marks > 0) ? marks : 1;
            Answers = new AnswerList();
        }

       public abstract void Display();
       public abstract bool CheckAnswer(Answer StudentAnswer);

        public override string ToString() => $"[{GetType().Name}] {Header} - {Body} ({Marks} marks)";


        public override bool Equals(object? obj)
        {
            if(obj is Question other)
            {
                return this.Header == other.Header&&Body==other.Body;
            }
            return false ;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Header,Body);
        }
    }
}
