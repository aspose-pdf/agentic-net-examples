// Add Page Numbers Starting at 5 to PDF
//
// Demonstrates how to load a PDF, create a PageNumberStamp with a custom starting number, apply it
// to every page, and save the updated document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF; using ensures the Document is disposed properly
        using (Document doc = new Document(inputPath))
        {
            // Create a PageNumberStamp and configure it
            PageNumberStamp pageNumberStamp = new PageNumberStamp
            {
                StartingNumber = 5,                     // start numbering at 5
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Bottom
                // Additional properties (e.g., Text, FontSize) can be set here if needed
            };

            // Apply the stamp to each page individually
            foreach (Page page in doc.Pages)
            {
                page.AddStamp(pageNumberStamp);
            }

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with page numbers starting at 5: {outputPath}");
    }
}