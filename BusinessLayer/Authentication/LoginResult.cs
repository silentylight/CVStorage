namespace BusinessLayer.Authentication;

public record LoginResult(string AccessToken, DateTime ExpiresAtUtc);
