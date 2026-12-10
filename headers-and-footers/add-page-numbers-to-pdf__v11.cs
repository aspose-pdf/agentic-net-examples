// Add Page Numbers to PDF Using PageNumberStamp
//
// Demonstrates loading a PDF, creating a PageNumberStamp with a custom format, applying it to each
// page, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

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

        // Load the PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Create a page number stamp with the desired format.
            PageNumberStamp pageNumberStamp = new PageNumberStamp
            {
                // {0} will be replaced by the current page number.
                Format = "[Page {0}]",
                // Optional visual settings.
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Bottom,
                BottomMargin = 20
            };

            // Apply the stamp to each page individually.
            foreach (Page page in doc.Pages)
            {
                page.AddStamp(pageNumberStamp);
            }

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Page numbers added and saved to '{outputPath}'.");
    }
}
