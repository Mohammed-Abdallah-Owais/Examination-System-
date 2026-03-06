using Examination_System.Answer_Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_System.Questions_Classes
{
    internal class ChooseAllQuestion : Question
    {
       public List<Answer> CorrectAnswers;
        public ChooseAllQuestion( string header, string body, int marks,List<Answer> correctAnswers,AnswerList answerList) : base( header, body, marks)
        {
            if (answerList == null || answerList.Count < 2)
                throw new ArgumentException("ChooseAllQuestion must have at least 2 answers.");
            this.CorrectAnswers = correctAnswers;
            this.Answers = answerList;
        }

        public override bool CheckAnswer(Answer StudentAnswer)
        {
            if (StudentAnswer == null || string.IsNullOrEmpty(StudentAnswer.Text))
                return false;

            string[] student_answers = StudentAnswer.Text.Split(',');

            
            if (student_answers.Length != CorrectAnswers.Count)
                return false;

            
            List<int> studentIds = new List<int>();
            foreach (var ans in student_answers)
                studentIds.Add(int.Parse(ans.Trim()));

            foreach (var correct in CorrectAnswers)
            {
                if (!studentIds.Contains(correct.id))
                    return false;
            }

            return true; // ✅ all correct answers matched
        }

        public override void Display()
        {
            Console.WriteLine($"\n{Header}");
            Console.WriteLine($"  {Body}");
            foreach (var answer in this.Answers.Answers)
                Console.WriteLine($"  {answer}");
            Console.WriteLine($"  [Select ALL correct answers, comma-separated]");
            Console.WriteLine($"  (Marks: {Marks})");
        }
    }
}
