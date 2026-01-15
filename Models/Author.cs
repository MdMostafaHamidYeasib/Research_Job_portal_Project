using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResearchLinkApp.Models
{
    public class Author
    {
        public int AuthorID { get; set; }
        public int UserID { get; set; }
        public string Degree { get; set; }
        public string University { get; set; }
        public bool IsTopResearcher { get; set; }

       
    }
}
