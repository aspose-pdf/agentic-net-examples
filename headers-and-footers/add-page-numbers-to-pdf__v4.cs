// Add Page Numbers to PDF Pages
//
// Demonstrates loading a PDF, creating a PageNumberStamp with a 20‑point bottom margin, applying it
// to every page, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a page number stamp
            PageNumberStamp pageNumberStamp = new PageNumberStamp
            {
                // Set bottom margin to 20 points
                BottomMargin = 20
                // Additional optional settings (e.g., alignment) can be set here
            };

            // Add the stamp to every page in the document
            foreach (Page page in doc.Pages)
            {
                page.AddStamp(pageNumberStamp);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Page numbers added and saved to '{outputPath}'.");
    }
}