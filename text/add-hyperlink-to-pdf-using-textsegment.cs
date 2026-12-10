// Add Hyperlink to PDF Using TextSegment
//
// The example loads an existing PDF, creates a TextSegment containing a web hyperlink, places it on
// the first page via a TextFragment, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a TextSegment that represents a hyperlink
            TextSegment linkSegment = new TextSegment("Visit Aspose")
            {
                // Assign a WebHyperlink instance directly; the IsHyperlink property does not exist
                Hyperlink = new WebHyperlink("https://www.aspose.com")
            };

            // Create a TextFragment and add the hyperlink segment to it
            TextFragment fragment = new TextFragment();
            fragment.Segments.Add(linkSegment);

            // Position the fragment on the first page (coordinates are in points)
            fragment.Position = new Position(100, 700); // x = 100, y = 700

            // Add the fragment to the page's paragraph collection
            Page firstPage = doc.Pages[1]; // 1‑based indexing
            firstPage.Paragraphs.Add(fragment);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with hyperlink to '{outputPath}'.");
    }
}
