using Examination_System.Answer_Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_System.Questions_Classes
{
    internal class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion( string header, string body, int marks,bool _correctAnswer) : base(header, body, marks)
        {
            var TrueAnswer = new Answer(1, "True");
            var FalseAnswer = new Answer(2, "False");
            Answers.Add(TrueAnswer);
            Answers.Add(FalseAnswer);
            CorrectAnswer = _correctAnswer ? TrueAnswer : FalseAnswer;
        }

        public override bool CheckAnswer(Answer StudentAnswer)
        {
            if (StudentAnswer == null) 
                return false;
            return CorrectAnswer.Equals(StudentAnswer);  
        }

        public override void Display()
        {
            Console.WriteLine($"\n{Header}");
            Console.WriteLine($"  {Body}");
            Console.WriteLine($"  1. True");
            Console.WriteLine($"  2. False");
            Console.WriteLine($"  (Marks: {Marks})");
        }
    }
}
