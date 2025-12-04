using CurrencyExchange.Data;
using CurrencyExchange.Helpers;
using Microsoft.EntityFrameworkCore;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly JwtTokenGenerator _token;

    public AuthService(AppDbContext db, JwtTokenGenerator token)
    {
        _db = db;
        _token = token;
    }

    public async Task<string> RegisterAsync(string username, string password)
    {
        var user = new User
        {
            Username = username,
            PasswordHash = PasswordHasher.Hash(password)
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return _token.Generate(user.Id, user.Username);
    }

    public async Task<string> LoginAsync(string username, string password)
    {
        var user = await _db.Users.FirstOrDefaultAsync(x => x.Username == username);
        if (user == null) return null;

        if (!PasswordHasher.Verify(password, user.PasswordHash)) return null;

        return _token.Generate(user.Id, user.Username);
    }
}
