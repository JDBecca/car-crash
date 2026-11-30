using System.Threading.Tasks;
using System;
using Godot;

namespace CarCrash;

public class AuthService
{
    private readonly IUserRepository _user;
    private readonly IScoreRepository _score;
    public AuthService(IUserRepository user, IScoreRepository score) { _user = user; _score = score; }

    public async Task<AuthResult> LoginAsync(string username, string password, int score)
    {
        string hash = password.Sha256Text();
        DateTime now = DateTime.Now;

        UsernameLookup lookup = await _user.LookupUsernameAsync(username);

        if (lookup == UsernameLookup.Error) { return AuthResult.DatabaseError; }
        if (lookup == UsernameLookup.NotFound) { return AuthResult.UserNotFound; }

        AuthResult isAuthenticated = await _user.UserValidationAsync(username, hash, now);
        if (isAuthenticated == AuthResult.InvalidCredentials) { return AuthResult.InvalidCredentials; }
        else if (isAuthenticated == AuthResult.DatabaseError) { return AuthResult.DatabaseError; }

        int? userId = await _user.GetUserIdAsync(username, hash);
        if (userId == null) { return AuthResult.DatabaseError; }

        bool saved = await _score.SaveScoreAsync((int)userId, score, now);
        return saved ? AuthResult.Ok : AuthResult.DatabaseError;
    }

    public async Task<AuthResult> RegisterAndLoginAsync(string username, string password, int score)
    {
        bool isRegistered = await _user.UserRegisterAsync(username, password.Sha256Text(), DateTime.Now) is AuthResult.Ok;
        if (!isRegistered) { return AuthResult.DatabaseError; }

        return await LoginAsync(username, password, score);
    }
}