using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_System.Answer_Classes
{
    internal class Answer:IComparable<Answer>
    {

        public int id {  get; set; }
        public  string Text { get; set; }

        public Answer() { }
        public Answer(int id) 
        {
            this.id = id;
            Text = string.Empty;
        }
        public Answer(int id,string text)
        {
            this.id = id;
            Text = text;
        }
        public override string ToString() =>  $"[{id}] [{Text}]";
       
        public override bool Equals(object? obj)
        {
            if(obj is Answer other)
            {
                return id==other.id;
            }
            return false ;
           
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(id);
        }

      

        public int CompareTo(Answer? other)
        {
            if(other==null) return 1 ;
            return this.id.CompareTo(other.id); ;
        }
    }
}
