using Examination_System.Answer_Classes;
using Examination_System.Questions_Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_System.Exam_Classes
{
    internal class FinalExam : Exam
    {
        public FinalExam(int timeOfExam, int numberOfQuestions, List<Question> questions, Subject subject) : base(timeOfExam, numberOfQuestions, questions, subject)
        {
        }

        public override void ShowExam()
        {
            Console.WriteLine($"Final Exam started , the subject is {Subject}");
            foreach (var question in Questions)
            {
                question.Display();


                if (question is ChooseAllQuestion)
                {
                    Console.Write("Your Answers (comma separated): ");
                    string user_input = Console.ReadLine();
                    QuestionAnswerDictionary[question] = new Answer(0, user_input);
                }
                else
                {
                    Console.Write("Your Answer (id): ");
                    int user_answer_id = int.Parse(Console.ReadLine());
                    QuestionAnswerDictionary[question] = new Answer(user_answer_id, "");
                }
            }
        }
        public override void Finish()
        {
            base.Finish();
            Console.WriteLine("---------------------------------");
            Console.WriteLine($"here is the questions and Your Answers");
            foreach (var question in Questions)
            {
                question.Display();
                Console.WriteLine($"Your answer is {QuestionAnswerDictionary[question]}");
            }
            
        }
    }
}
