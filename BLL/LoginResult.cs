namespace CERP.BLL
{
    public class LoginResult
    {
        public bool Succeeded { get; set; }
        public string ErrorMessage { get; set; }
        public CERP.Models.CurrentUser User { get; set; }

        public static LoginResult Fail(string message)
        {
            return new LoginResult { Succeeded = false, ErrorMessage = message };
        }

        public static LoginResult Ok(CERP.Models.CurrentUser user)
        {
            return new LoginResult { Succeeded = true, User = user };
        }
    }
}
