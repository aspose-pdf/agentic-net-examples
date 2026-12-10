// Create PDF Page Count Report
//
// Opens an existing PDF, retrieves the total number of pages, adds a new page displaying that
// count, and saves the result as a new document.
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
        const string inputPath = "Sample63.pdf";
        const string outputPath = "Sample63CountReport.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the existing PDF
        using (Document doc = new Document(inputPath))
        {
            // Get the current number of pages (1‑based indexing)
            int pageCount = doc.Pages.Count;

            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Create a text fragment that shows the page count
            TextFragment tf = new TextFragment($"Total pages: {pageCount}");
            tf.TextState.FontSize = 14;
            tf.TextState.ForegroundColor = Aspose.Pdf.Color.Black;
            tf.Position = new Position(50, 750); // X,Y coordinates in points

            // Add the text fragment to the new page
            newPage.Paragraphs.Add(tf);

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Report saved to '{outputPath}'.");
    }
}