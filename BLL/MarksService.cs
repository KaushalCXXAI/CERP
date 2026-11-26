using CERP.Models;

namespace CERP.BLL
{
    public static class MarksService
    {
        public static bool Validate(Mark mark, out string errorMessage)
        {
            if (mark.MaximumMarks <= 0)
            {
                errorMessage = "Maximum marks must be greater than zero.";
                return false;
            }

            if (mark.ObtainedMarks < 0)
            {
                errorMessage = "Obtained marks cannot be negative.";
                return false;
            }

            if (mark.ObtainedMarks > mark.MaximumMarks)
            {
                errorMessage = "Obtained marks cannot be greater than maximum marks.";
                return false;
            }

            errorMessage = null;
            return true;
        }
    }
}
