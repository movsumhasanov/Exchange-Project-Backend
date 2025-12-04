public class JwtTokenGenerator
{
    public string Generate(int userId, string username)
    {
        return $"{userId}-{username}-{Guid.NewGuid()}";
    }
}
