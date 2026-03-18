using BCrypt.Net;
var hash = BCrypt.Net.BCrypt.HashPassword("Admin@123");
System.Console.WriteLine(hash);
