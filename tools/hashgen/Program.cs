using Microsoft.AspNetCore.Identity;

var hasher = new PasswordHasher<object>();
string password = "Passw0rd!";

// Генерируем ДВА разных хэша (из-за соли они будут разные)
string hash1 = hasher.HashPassword(null!, password);
string hash2 = hasher.HashPassword(null!, password);

Console.WriteLine($"Password: {password}");
Console.WriteLine();
Console.WriteLine($"Hash 1 (dispatcher): {hash1}");
Console.WriteLine($"Hash 2 (engineer):   {hash2}");
Console.WriteLine();

// Проверяем оба
Console.WriteLine($"Verify hash1: {hasher.VerifyHashedPassword(null!, hash1, password) == PasswordVerificationResult.Success}");
Console.WriteLine($"Verify hash2: {hasher.VerifyHashedPassword(null!, hash2, password) == PasswordVerificationResult.Success}");
Console.WriteLine($"Verify hash1 с неверным паролем: {hasher.VerifyHashedPassword(null!, hash1, "wrong") == PasswordVerificationResult.Success}");