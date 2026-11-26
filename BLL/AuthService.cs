using CERP.DAL;
using CERP.Models;

namespace CERP.BLL
{
    public class AuthService
    {
        private readonly UserDAL _userDAL;

        public AuthService()
        {
            _userDAL = new UserDAL();
        }

        public LoginResult Authenticate(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return LoginResult.Fail("Enter both username and password.");
            }

            var account = _userDAL.GetByUsername(username.Trim());
            if (account == null || !account.IsActive)
            {
                return LoginResult.Fail("Invalid username or password.");
            }

            if (!PasswordHasher.Verify(password, account.PasswordHash, account.PasswordSalt))
            {
                return LoginResult.Fail("Invalid username or password.");
            }

            if (account.Role != "Admin" && account.Role != "Faculty" && account.Role != "Student")
            {
                return LoginResult.Fail("This account does not have access to the ERP system.");
            }

            if (account.Role == "Student" && !account.StudentId.HasValue)
            {
                return LoginResult.Fail("This student account is not linked to a student record.");
            }

            return LoginResult.Ok(ToCurrentUser(account));
        }

        public LoginResult AuthenticateStudent(string username, string password)
        {
            return Authenticate(username, password);
        }

        private static CurrentUser ToCurrentUser(UserAccount account)
        {
            return new CurrentUser
            {
                UserId = account.UserId,
                Username = account.Username,
                FullName = account.FullName,
                Role = account.Role,
                Email = account.Email,
                FacultyId = account.FacultyId,
                StudentId = account.StudentId
            };
        }
    }
}
