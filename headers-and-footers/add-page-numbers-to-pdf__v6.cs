// Add Page Numbers to PDF Using PageNumberStamp
//
// Demonstrates loading a PDF, creating a PageNumberStamp, setting its font size, applying it to
// every page, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a stamp that will display page numbers
            PageNumberStamp pageNumberStamp = new PageNumberStamp();

            // Set the font size of the page number text to 12 points
            pageNumberStamp.TextState.FontSize = 12;

            // Add the stamp to every page (Aspose.Pdf uses 1‑based page indexing)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                doc.Pages[i].AddStamp(pageNumberStamp);
            }

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with page numbers saved to '{outputPath}'.");
    }
}