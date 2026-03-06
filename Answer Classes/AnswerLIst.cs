using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_System.Answer_Classes
{
    internal class AnswerList
    {
        public List<Answer> Answers = new List<Answer>();
        public int Count
        { 
            get { return Answers.Count(); }
        }
        public void Add(Answer answer)
        {
            if(answer == null)
                return;
            Answers.Add(answer); 
        }
        public Answer GetById(int id)
        {

            foreach(Answer answer in Answers)
            {
                if(answer.id == id) return answer;
            }
            return null;
        }
        public Answer this[int id]
        {
            get
            {
                if(id > 0)
                     return Answers[id];
                return null;
            }
        }
    }
}
