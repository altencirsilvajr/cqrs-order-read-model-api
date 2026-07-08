namespace CqrsOrderReadModelApi.ArchitectureTests;

public sealed class ReadmeGovernanceTests
{
    [Fact]
    public void Readme_should_expose_the_interview_decisions_section()
    {
        var repositoryRoot = ArchitectureTestRepository.FindRoot();
        var readmePath = Path.Combine(repositoryRoot, "README.md");

        var content = File.ReadAllText(readmePath);

        Assert.Contains("## Decisoes Que Eu Consigo Defender Em Entrevista", content, StringComparison.Ordinal);
    }
}
