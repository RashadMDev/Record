namespace Record;

public record LoginDTO
{
      public string Username { get; init; }
      public string Password { get; init; }
      public int Age { get; init; }
      public double Height { get; init; }

      public LoginDTO(string username, string password, int age, double height)
      {
            Username = username;
            Password = password;
            Age = age;
            Height = height;
      }
}