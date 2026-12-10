// Add Custom-Sized Page to PDF
//
// The example opens (or creates) a PDF, adds a new page, sets its dimensions to 600 × 800 points,
// and saves the document as BlankCustomSize.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Path to the source PDF (can be an existing file or a new blank one)
        const string sourcePath = "input.pdf";
        const string outputPath = "BlankCustomSize.pdf";

        // Ensure the source file exists; if not, create an empty PDF document
        if (!File.Exists(sourcePath))
        {
            using (Document emptyDoc = new Document())
            {
                emptyDoc.Save(sourcePath);
            }
        }

        // Open the PDF, add a new page, set its size, and save the result
        using (Document doc = new Document(sourcePath))
        {
            // Add a new page at the end of the document (pages are 1‑based)
            Page newPage = doc.Pages.Add();

            // Set custom page dimensions: 600 points width, 800 points height
            newPage.PageInfo.Width = 600;
            newPage.PageInfo.Height = 800;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}