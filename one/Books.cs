using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace one
{
    internal class Books
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int year { get; set; }
        public int AuthorId { get; set; }
        public Author Author { get; set; }
    }
}
