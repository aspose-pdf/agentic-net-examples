// Insert Text into First Page of PDF
//
// Shows how to load a PDF with Aspose.Pdf, add a text fragment to the first page, and save the
// modified document.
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
        const string inputPath = "Sample2.pdf";
        const string outputPath = "SampleInserted.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least one page (pages are 1‑based)
                if (doc.Pages.Count < 1)
                {
                    Console.Error.WriteLine("The document contains no pages.");
                    return;
                }

                // Create a text fragment to insert
                TextFragment fragment = new TextFragment("Inserted Sample");
                // Position the text (coordinates are in points; origin is bottom‑left)
                fragment.Position = new Position(100, 700);
                // Optional styling
                fragment.TextState.FontSize = 12;
                fragment.TextState.ForegroundColor = Aspose.Pdf.Color.Black;

                // Add the fragment to the first page
                Page firstPage = doc.Pages[1];
                firstPage.Paragraphs.Add(fragment);

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Successfully saved: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}