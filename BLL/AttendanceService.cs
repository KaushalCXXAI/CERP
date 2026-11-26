using System;

namespace CERP.BLL
{
    public static class AttendanceService
    {
        public static bool ValidateDate(DateTime date, out string errorMessage)
        {
            if (date.Date > DateTime.Today)
            {
                errorMessage = "Attendance date cannot be in the future.";
                return false;
            }

            errorMessage = null;
            return true;
        }

        public static double CalculatePercentage(int presentClasses, int totalClasses)
        {
            return totalClasses == 0 ? 0 : Math.Round(presentClasses * 100.0 / totalClasses, 1);
        }
    }
}
