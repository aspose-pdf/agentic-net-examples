// Add a New Page with Text to a PDF
//
// Demonstrates loading an existing PDF, appending a blank page, placing a "Update" text fragment on
// it, and saving the result as a new file.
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
        const string inputPath = "Sample29.pdf";
        const string outputPath = "SampleUpdate.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Create a text fragment containing the word "Update"
            TextFragment tf = new TextFragment("Update")
            {
                // Position the text on the page (coordinates in points)
                Position = new Position(100, 700),
                // Set visual appearance
                TextState = { FontSize = 24, Font = FontRepository.FindFont("Arial") }
            };

            // Insert the text fragment into the new page
            newPage.Paragraphs.Add(tf);

            // Save the modified PDF as a new file
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}