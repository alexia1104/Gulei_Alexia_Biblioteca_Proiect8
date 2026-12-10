// Rag/Chunker.cs
// Împarte un document Markdown în fragmente (chunks).
// Trei moduri, pentru Misiunea 3:
//   "document"  = tot documentul este un singur fragment
//   "sectiuni"  = câte un fragment pentru fiecare titlu "## ..."
//   "propozitii"= câte un fragment pentru fiecare propoziție, cu titlul secțiunii în față

public static class Chunker
{
    // Parametrii experimentului
    public const int ChunkSize = 300;
    public const int ChunkOverlap = 75;

    public static List<(string Title, string Text)> Split(
        string markdown, string mode)
    {
        var sections = new List<(string Title, string Text)>();
        string? title = null;
        var body = new List<string>();

        foreach (var raw in markdown.Split('\n'))
        {
            var line = raw.TrimEnd('\r');

            if (line.StartsWith("## "))
            {
                if (title is not null)
                    sections.Add((title, string.Join(" ", body).Trim()));

                title = line[3..].Trim();
                body.Clear();
            }
            else if (title is not null &&
                     line.Trim().Length > 0 &&
                     !line.StartsWith(">"))
            {
                body.Add(line.Trim());
            }
        }

        if (title is not null)
            sections.Add((title, string.Join(" ", body).Trim()));

        return mode switch
        {
            //document complet
            "document" =>
            [
                ("Regulamentul Bibliotecii (tot documentul)",
                string.Join("\n",
                    sections.Select(s => $"{s.Title}. {s.Text}")))
            ],

            //propozitii
            "propozitii" => sections
                .SelectMany(s => s.Text
                    .Split(". ",
                        StringSplitOptions.RemoveEmptyEntries |
                        StringSplitOptions.TrimEntries)
                    .Select((p, i) =>
                        ($"{s.Title} ({i + 1})",
                         $"{s.Title}: {p.TrimEnd('.')}.")))
                .ToList(),

            // C1 - Sectiuni
            "sectiuni" => sections
                .Select(s => (s.Title, $"{s.Title}. {s.Text}"))
                .ToList(),

            // C2 - Fixed-size Chunking
            "fixed" => SplitBySize(sections, ChunkSize, 0),

            // C3 - Sliding Window Chunking
            "overlap" => SplitBySize(
                sections, ChunkSize, ChunkOverlap),

            // Strategie necunoscuta
            _ => throw new ArgumentException(
                $"Strategie necunoscuta: {mode}")
        };
    }

    private static List<(string Title, string Text)> SplitBySize(
        List<(string Title, string Text)> sections,
        int chunkSize,
        int overlap)
    {
        var chunks = new List<(string Title, string Text)>();

        int step = chunkSize - overlap;

        foreach (var section in sections)
        {
            string text = $"{section.Title}. {section.Text}";
            int chunkNumber = 1;

            for (int start = 0; start < text.Length; start += step)
            {
                int length = Math.Min(
                    chunkSize, text.Length - start);

                string fragment = text.Substring(start, length);

                chunks.Add((
                    $"{section.Title} ({chunkNumber})",
                    fragment
                ));

                chunkNumber++;

                if (start + length >= text.Length)
                    break;
            }
        }

        return chunks;
    }
}

