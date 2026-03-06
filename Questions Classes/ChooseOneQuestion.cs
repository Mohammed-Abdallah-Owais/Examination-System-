using Examination_System.Answer_Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_System.Questions_Classes
{
    internal class ChooseOneQuestion : Question
    {
        public ChooseOneQuestion( string header, string body, int marks,Answer CorrectAnswer,AnswerList answerList) : base( header, body, marks)
        {
            if (answerList == null || answerList.Count < 2)
                throw new ArgumentException("ChooseOneQuestion must have at least 2 answers.");
            this.CorrectAnswer = CorrectAnswer;
            Answers = answerList;
        }

        public override bool CheckAnswer(Answer StudentAnswer)
        {
            if (StudentAnswer == null) 
                return false;
            return this.CorrectAnswer.Equals(StudentAnswer);
        }

        public override void Display()
        {
            Console.WriteLine($"\n{Header}");
            Console.WriteLine($"  {Body}");
            foreach(var answer in Answers.Answers)
                Console.WriteLine($"  {answer}");
            Console.WriteLine($"  (Marks: {Marks})");

        }
    }
}
