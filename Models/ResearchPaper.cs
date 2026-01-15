using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResearchLinkApp.Models
{
    public class ResearchPaper
    {
        public int PaperID { get; set; }
        public string Title { get; set; }
        public string JournalLink { get; set; }
        public string ThumbnailLink { get; set; }
        public int DomainID { get; set; }
        public int AuthorID { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }



    }
}
