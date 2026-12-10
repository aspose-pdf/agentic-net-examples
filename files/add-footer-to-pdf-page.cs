// Add Footer to a New PDF Page
//
// Demonstrates loading an existing PDF, adding a blank page, placing a footer text fragment at the
// bottom of the new page, and saving the result as a new file.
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
        const string inputPath = "Sample33.pdf";
        const string outputPath = "SampleFooter.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF document
        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Create a text fragment containing the footer text
            TextFragment footer = new TextFragment("Footer");

            // Position the footer near the bottom of the page
            // Coordinates are measured from the bottom‑left corner
            double xPosition = 50;   // 50 points from the left edge
            double yPosition = 30;   // 30 points from the bottom edge
            footer.Position = new Position(xPosition, yPosition);

            // Add the text fragment to the page's paragraph collection
            newPage.Paragraphs.Add(footer);

            // Save the modified PDF to a new file
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with footer to '{outputPath}'.");
    }
}