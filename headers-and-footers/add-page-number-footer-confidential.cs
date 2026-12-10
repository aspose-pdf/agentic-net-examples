// Add Page Number Footer with Confidential Text to PDF
//
// Demonstrates loading a PDF, creating a PageNumberStamp as a footer with a custom format, applying
// it to every page, and saving the result.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a PageNumberStamp which will act as a footer on each page
            PageNumberStamp footer = new PageNumberStamp
            {
                // Position the stamp at the bottom center of the page
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Bottom,
                BottomMargin        = 10, // distance from the bottom edge (points)

                // Define the text format: page number followed by " - Confidential"
                Format = "{0} - Confidential"
            };

            // Apply the stamp to every page in the document
            foreach (Page page in doc.Pages)
            {
                page.AddStamp(footer);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with footer to '{outputPath}'.");
    }
}