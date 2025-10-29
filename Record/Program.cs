namespace Record;

class Program
{
    static void Main(string[] args)
    {
        #region Extension calls
        // Helper.MyCustomPowMethod(2, 4);

        // double num = 2;
        // num.MyCustomPowMethodExtension(4);
        // double result = Helper.MyCustomPowMethod(2, 4);
        // Console.WriteLine(result);

        // double num = 2;

        // double result = num.MyCustomPowMethodExtension(4);
        // System.Console.WriteLine(result);

        // string str = "Hello, World!";
        // bool isLonger = str.IsLongerThan(5);
        // System.Console.WriteLine(isLonger);
        #endregion

        #region Record vs Class

        // LoginDTO loginDTO = new LoginDTO();
        // loginDTO.Username = "Rashad";
        // loginDTO.Password = "rashad123";


        // System.Console.Write("Username: ");
        // string username = Console.ReadLine();
        // System.Console.Write("Password: ");
        // string password = Console.ReadLine();
        // LoginDTO loginDTOCheck = new LoginDTO();
        // loginDTOCheck.Username = username;
        // loginDTOCheck.Password = password;

        // if (loginDTO.Equals(loginDTOCheck))
        // {
        //     System.Console.WriteLine("Login successful!");
        // }
        // else
        // {
        //     System.Console.WriteLine("Login failed!");
        // }


        // LoginDTO rashad = new LoginDTO("rashad", "rashad123", 25, 5.9);

        // LoginDTO nihad = new LoginDTO("nihad", "rashad123", 25, 5.9);


        // rashad = nihad;
        // System.Console.WriteLine(rashad.Username + " rashad");
        // System.Console.WriteLine(nihad.Username + " nihad");

        // if (rashad == nihad)
        // {
        //     System.Console.WriteLine("Logged in successfully");
        // }
        // else
        // {
        //     System.Console.WriteLine("Not Equal");
        // }
        // rashad.Username = "Rashad";
        // rashad.Password = "rashad123";
        // rashad.Age = 25;
        // System.Console.WriteLine(rashad + " rashad");

        // rashad.Username = "RashadNew";

        // LoginDTO nihad = rashad with { Age = 30, Height = 6.1 };
        // System.Console.WriteLine(nihad + " nihad");

        #endregion

    }
}
