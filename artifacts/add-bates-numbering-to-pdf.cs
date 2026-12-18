// Add Bates Numbering to PDF Pages
//
// The example loads a PDF, defines a batch of pagination artifacts, and inserts Bates numbers as
// TextFragment objects on the specified pages before saving the document.
//
// Aspose.PDF for .NET 26.12.0 example (Artifacts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    // Simple POCO that mirrors the properties we need for Bates numbering.
    // It is *not* the abstract Aspose.Pdf.Facades.PaginationArtifact.
    private class PaginationArtifact
    {
        public int    StartPage;          // first page to number (1‑based)
        public int    EndPage;            // 0 = till the end of the document
        public string Prefix;             // text before the number
        public string Suffix;             // text after the number
        public int    NumberOfDigits;     // zero‑pad length
        public int    StartNumber;        // first number in the series
        public float  X;                  // horizontal position (points)
        public float  Y;                  // vertical position (points)
        public float  FontSize;           // font size for the number
        public HorizontalAlignment   HorizontalAlignment; // left / center / right
        public VerticalAlignment     VerticalAlignment;   // top / center / bottom
    }

    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_bates.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Define a batch of pagination artifacts (Bates numbering)
        PaginationArtifact[] artifacts = new PaginationArtifact[]
        {
            new PaginationArtifact
            {
                StartPage          = 1,
                EndPage            = 0,               // till the end of the document
                Prefix             = "DOC-",
                Suffix             = "",
                NumberOfDigits     = 6,
                StartNumber        = 1,
                X                  = 500,
                Y                  = 20,
                FontSize           = 12,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment   = VerticalAlignment.Bottom
            },
            new PaginationArtifact
            {
                StartPage          = 5,
                EndPage            = 10,
                Prefix             = "SEC-",
                Suffix             = "",
                NumberOfDigits     = 4,
                StartNumber        = 100,
                X                  = 50,
                Y                  = 800,
                FontSize           = 10,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment   = VerticalAlignment.Top
            }
        };

        // Load the PDF using the core Document API (no Facades)
        Document doc = new Document(inputPath);
        int totalPages = doc.Pages.Count;

        foreach (var art in artifacts)
        {
            int start = Math.Max(1, art.StartPage);
            int end   = art.EndPage == 0 ? totalPages : Math.Min(art.EndPage, totalPages);

            for (int pageNum = start; pageNum <= end; pageNum++)
            {
                // Calculate the sequential number for this page within the artifact range
                int sequence = art.StartNumber + (pageNum - start);
                string number = sequence.ToString().PadLeft(art.NumberOfDigits, '0');
                string text   = $"{art.Prefix}{number}{art.Suffix}";

                // Create a TextFragment and position it according to the artifact definition
                TextFragment tf = new TextFragment(text)
                {
                    Position = new Position(art.X, art.Y),
                    HorizontalAlignment = art.HorizontalAlignment,
                    VerticalAlignment   = art.VerticalAlignment
                };
                tf.TextState.FontSize = art.FontSize;
                // Use a common font; you can replace "Helvetica" with any installed font name.
                tf.TextState.Font = FontRepository.FindFont("Helvetica");

                // Add the fragment to the page's paragraph collection
                doc.Pages[pageNum].Paragraphs.Add(tf);
            }
        }

        // Save the modified PDF
        doc.Save(outputPath);
        Console.WriteLine($"Bates numbering added. Saved to '{outputPath}'.");
    }
}
