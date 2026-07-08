using System.Globalization;

namespace CqrsOrderReadModelApi.ArchitectureTests;

public sealed class JournalGovernanceTests
{
    [Fact]
    public void All_journals_should_declare_adr_traceability()
    {
        var repositoryRoot = ArchitectureTestRepository.FindRoot();
        var journalDirectory = Path.Combine(repositoryRoot, "journal");

        var journalsMissingAdrStatus = Directory
            .EnumerateFiles(journalDirectory, "*.md", SearchOption.TopDirectoryOnly)
            .Select(JournalFile.FromPath)
            .Where(journal => !DeclaresAdrStatus(File.ReadAllText(journal.FullPath)))
            .Select(journal => journal.FileName)
            .Order(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        Assert.Empty(journalsMissingAdrStatus);
    }

    private static bool DeclaresAdrStatus(string content)
    {
        return content.Contains("Rastreabilidade ADR", StringComparison.Ordinal)
            && (content.Contains("Novo ADR criado:", StringComparison.Ordinal)
                || content.Contains("ADR aplicado:", StringComparison.Ordinal)
                || content.Contains("Decisao local sem ADR novo:", StringComparison.Ordinal));
    }

    private sealed record JournalFile(string FullPath, string FileName, int Number)
    {
        public static JournalFile FromPath(string fullPath)
        {
            var fileName = Path.GetFileName(fullPath);

            return new JournalFile(
                fullPath,
                fileName,
                ParseJournalNumber(fileName));
        }

        private static int ParseJournalNumber(string fileName)
        {
            var separatorIndex = fileName.IndexOf('-', StringComparison.Ordinal);
            if (separatorIndex <= 0)
            {
                throw new InvalidOperationException(
                    $"Journal file '{fileName}' does not start with a numeric prefix.");
            }

            var prefix = fileName[..separatorIndex];
            if (!int.TryParse(prefix, NumberStyles.None, CultureInfo.InvariantCulture, out var number))
            {
                throw new InvalidOperationException(
                    $"Journal file '{fileName}' does not start with a valid numeric prefix.");
            }

            return number;
        }
    }
}
