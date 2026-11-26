namespace CERP.Models
{
    public class CurrentUser
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public string Email { get; set; }
        public int? FacultyId { get; set; }
        public int? StudentId { get; set; }

        public bool IsAdmin
        {
            get { return Role == "Admin"; }
        }

        public bool IsFaculty
        {
            get { return Role == "Faculty"; }
        }

        public bool IsStudent
        {
            get { return Role == "Student"; }
        }
    }
}
