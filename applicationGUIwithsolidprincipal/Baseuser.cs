namespace CheeziousSystem
{
    public abstract class BaseUser
    {
        private string username;
        private string password;

        public BaseUser(string username, string password)
        {
            this.username = username;
            this.password = password;
        }

        public string GetUsername() {
            return username;
        }
        public string GetPassword() 
        {
            return password;
        }
        public abstract string GetRole();
        public string GetWelcomeMessage()
        {
            return "Welcome, " + username + " | Role: " + GetRole();
        }
    }
    public class Customer : BaseUser
    {
        public Customer(string username, string password) : base(username, password) 
        { }
        public override string GetRole()
        {
            return "Customer"; 
        
        }
    }

    public class Manager : BaseUser
    {
        public Manager(string username, string password) : base(username, password) 
        { }
        public override string GetRole()
        {
            return "Manager";
        }
    }

    public class Admin : BaseUser
    {
        public Admin(string username, string password) : base(username, password)
        { }
        public override string GetRole() 
        {
            return "Admin"; 
        }
    }
}