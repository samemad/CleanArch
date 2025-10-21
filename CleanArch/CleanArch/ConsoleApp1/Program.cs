

var services = new ServiceCollection();

// Register services
services.AddScoped<UserService>();

// Build service provider
var serviceProvider = services.BuildServiceProvider();

// Resolve and use services
var userService = serviceProvider.GetRequiredService<UserService>();
var users = await userService.GetAllAsync();

foreach (var user in users)
{
    Console.WriteLine(user.ToString());
}