using System.Collections.Generic;
using System.Web.Mvc;

namespace CERP.Models
{
    public static class LookupHelper
    {
        public static IEnumerable<SelectListItem> SemesterOptions()
        {
            var items = new List<SelectListItem>();
            for (int i = 1; i <= 8; i++)
            {
                items.Add(new SelectListItem { Value = i.ToString(), Text = "Semester " + i });
            }
            return items;
        }
    }
}
