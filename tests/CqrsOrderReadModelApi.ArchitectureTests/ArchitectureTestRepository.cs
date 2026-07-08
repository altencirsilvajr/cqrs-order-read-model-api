namespace CqrsOrderReadModelApi.ArchitectureTests;

internal static class ArchitectureTestRepository
{
    public static string FindRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);

        while (current is not null)
        {
            if (File.Exists(Path.Combine(current.FullName, "PROJECT_VISION.md")))
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        throw new InvalidOperationException("Repository root could not be located from test execution directory.");
    }
}
