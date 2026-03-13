using System;
using System.Collections.Generic;
using System.Text;

namespace l5._1
{
    internal class Book
    {
        public String title = "Неизвестно";
        public int pages = 0;

        public Book(String title, int pages)
        {
            this.title = title;
            this.pages = pages;
        }

        public Book()
        {}

        public String getInfo()
        {
            return $"Книга: {title}, страниц: {pages}";
        }
    }
}
