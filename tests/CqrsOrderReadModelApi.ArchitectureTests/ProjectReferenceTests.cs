using System.Xml.Linq;

namespace CqrsOrderReadModelApi.ArchitectureTests;

public sealed class ProjectReferenceTests
{
    private const string DomainProject = "src/CqrsOrderReadModelApi.Domain/CqrsOrderReadModelApi.Domain.csproj";
    private const string ApplicationProject = "src/CqrsOrderReadModelApi.Application/CqrsOrderReadModelApi.Application.csproj";
    private const string InfrastructureProject = "src/CqrsOrderReadModelApi.Infrastructure/CqrsOrderReadModelApi.Infrastructure.csproj";
    private const string WebProject = "src/CqrsOrderReadModelApi.Web/CqrsOrderReadModelApi.Web.csproj";
    private const string DashboardProject = "src/CqrsOrderReadModelApi.Dashboard/CqrsOrderReadModelApi.Dashboard.csproj";
    private const string DomainTestsProject = "tests/CqrsOrderReadModelApi.DomainTests/CqrsOrderReadModelApi.DomainTests.csproj";
    private const string IntegrationTestsProject = "tests/CqrsOrderReadModelApi.IntegrationTests/CqrsOrderReadModelApi.IntegrationTests.csproj";
    private const string ArchitectureTestsProject = "tests/CqrsOrderReadModelApi.ArchitectureTests/CqrsOrderReadModelApi.ArchitectureTests.csproj";

    public static TheoryData<string, string[]> ExpectedProjectReferences => new()
    {
        { DomainProject, [] },
        { ApplicationProject, [DomainProject] },
        { InfrastructureProject, [ApplicationProject] },
        { WebProject, [ApplicationProject, InfrastructureProject] },
        { DashboardProject, [] },
        { DomainTestsProject, [DomainProject] },
        { IntegrationTestsProject, [WebProject] },
        { ArchitectureTestsProject, [] }
    };

    [Theory]
    [MemberData(nameof(ExpectedProjectReferences))]
    public void Projects_should_match_the_approved_dependency_direction(
        string projectRelativePath,
        string[] expectedReferences)
    {
        var repositoryRoot = ArchitectureTestRepository.FindRoot();
        var actualReferences = ReadProjectReferences(repositoryRoot, projectRelativePath);

        Assert.Equal(
            expectedReferences.Order(StringComparer.OrdinalIgnoreCase),
            actualReferences.Order(StringComparer.OrdinalIgnoreCase));
    }

    private static IReadOnlyCollection<string> ReadProjectReferences(
        string repositoryRoot,
        string projectRelativePath)
    {
        var projectPath = Path.Combine(repositoryRoot, projectRelativePath);
        var projectDirectory = Path.GetDirectoryName(projectPath)
            ?? throw new InvalidOperationException($"Project directory could not be resolved for '{projectPath}'.");

        var document = XDocument.Load(projectPath);

        return document
            .Descendants("ProjectReference")
            .Select(reference => reference.Attribute("Include")?.Value)
            .Where(include => !string.IsNullOrWhiteSpace(include))
            .Select(include => include!.Replace('\\', Path.DirectorySeparatorChar))
            .Select(include => include.Replace('/', Path.DirectorySeparatorChar))
            .Select(include => Path.GetFullPath(Path.Combine(projectDirectory, include)))
            .Select(path => Path.GetRelativePath(repositoryRoot, path))
            .Select(NormalizePath)
            .ToArray();
    }

    private static string NormalizePath(string path)
    {
        return path.Replace('\\', '/');
    }
}
