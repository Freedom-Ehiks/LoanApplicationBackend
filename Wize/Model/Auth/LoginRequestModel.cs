namespace Wize.Model.Auth
{
    public class LoginRequestModel
    {
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public int Id { get; internal set; }
    }
}
