using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CERP.Models
{
    public class Notice
    {
        public int NoticeId { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; }

        [Required(ErrorMessage = "Published date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Published Date")]
        public DateTime PublishedDate { get; set; }

        public string CreatedBy { get; set; }
        public int CreatedByUserId { get; set; }
    }

    public class NoticeListViewModel
    {
        public List<Notice> Notices { get; set; }
        public bool IsAdmin { get; set; }

        public NoticeListViewModel()
        {
            Notices = new List<Notice>();
        }
    }
}
