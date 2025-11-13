using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieApp.Models
{
    abstract class Media
    {
        private string _title;
        private string _author;
        private int _year;
        protected int Id;

        //public Media(int Id, string Title, string Author, int Year)
        //{
        //    this.Id = Id;
        //    this.Title = Title;
        //    this.Author = Author;
        //    this.Year = Year;
         
        //}

        public string Title
        {
            get { return _title; }
            set
            {
                if (value.Trim() != "")
                {
                    _title = value;
                }
                else
                {
                    Console.WriteLine("Title bos olmaz!");
                }
                _title= value;
            }
        }
        public string Author
        {
            get { return _author; }
            set { _author = value; }
        }
        public int Year
        {
            get { return _year; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Il menfi olmaz");

                }
                _year = value;
            }

        }
        //DisplayInfo
        public abstract void DisplayInfo();



    }

}
