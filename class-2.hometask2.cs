public class User
{
    private string _FirstName;
    private string _LastName;
    private string _UserName;
    private string _Password;
    private bool _IsLoggedIn;

    public void Login(string username, string password)
    {
        if (username == password)
        {
            Console.WriteLine("User logged in successfully");
        }
        else
        {
            Console.WriteLine("Your password or username is incorrect");
        }

        _UserName = username;
        _Password = password;
    }

    public void Logout(bool isLoggedIn)
    {
        bool isLoggedIn = false;
    }
    public string GetFullInfo()
    {
        return $"{_FirstName}{_LastName}{_IsLoggedIn}"
    }

}