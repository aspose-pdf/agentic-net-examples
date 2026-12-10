// Insert Text into First Page of PDF
//
// Shows how to open a PDF with Aspose.Pdf, add a text fragment to the first page, and save the
// updated document.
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
        const string inputPath  = "InputB.pdf";
        const string outputPath = "TextInsertedInputB.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the first page (1‑based indexing)
            Page firstPage = doc.Pages[1];

            // Create a text fragment with the desired content
            TextFragment fragment = new TextFragment("Inserted Text");

            // Optionally set position (coordinates in points)
            fragment.Position = new Position(100, 700); // X=100, Y=700

            // Add the text fragment to the page's paragraphs collection
            firstPage.Paragraphs.Add(fragment);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Text inserted and saved to '{outputPath}'.");
    }
}