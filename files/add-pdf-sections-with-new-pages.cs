// Add Sections to PDF by Inserting New Pages with Titles
//
// The example opens an existing PDF, appends three new pages, writes a section title on each page,
// and saves the result as a new PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "Sample62.pdf";
        const string outputPath = "Sample62Sections.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add three new pages at the end of the document
            for (int i = 0; i < 3; i++)
            {
                Page newPage = doc.Pages.Add();

                // Determine the section title for this page
                string title = i == 0 ? "Section A"
                             : i == 1 ? "Section B"
                             : "Section C";

                // Create a text fragment with formatting
                TextFragment tf = new TextFragment(title);
                tf.TextState.FontSize = 24;
                tf.TextState.FontStyle = FontStyles.Bold;
                tf.TextState.ForegroundColor = Aspose.Pdf.Color.Black;
                tf.Position = new Position(100, 700); // position near the top-left

                // Add the text fragment to the page's content
                newPage.Paragraphs.Add(tf);
            }

            // Save the modified PDF (PDF format is default)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved: {outputPath}");
    }
}