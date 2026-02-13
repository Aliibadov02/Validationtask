using AuthDemoMVC.Models;

namespace AuthDemoMVC.Services;

public static class AppDatabase
{
    public static List<User> Users { get; } = new();
    private static int _nextId = 1;

    public static int NextId() => _nextId++;
}
