using Examination_System.Answer_Classes;
using Examination_System.Questions_Classes;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Examination_System.Exam_Classes
{
    internal class PracticeExam : Exam
    {
        public PracticeExam(int timeOfExam, int numberOfQuestions, List<Question> questions, Subject subject) : base(timeOfExam, numberOfQuestions, questions, subject)
        {
        }

        public override void ShowExam()
        {
            Console.WriteLine($"practice Exam started , the subject is {Subject}");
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
            Console.WriteLine($"here is the questions and correct answers");
            foreach (var question in Questions)
            {
                question.Display();
                Console.WriteLine($"Your answer is {QuestionAnswerDictionary[question]}");
                if (question is ChooseAllQuestion)
                {
                    ChooseAllQuestion c = (ChooseAllQuestion)question;
                    string result = string.Join(", ", c.CorrectAnswers);
                    Console.WriteLine($"Correct answer is {result}");
                       ;
                }
                else
                {
                    Console.WriteLine($"Correct answer is {question.CorrectAnswer}");
                }
            }
            Console.WriteLine($"Your score is {Marks}");
        }

       
    }
}
