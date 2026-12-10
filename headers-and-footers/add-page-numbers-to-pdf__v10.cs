// Add Page Numbers to PDF Using PageNumberStamp
//
// Demonstrates loading a PDF, creating a PageNumberStamp with a custom "{0} / {1}" format, applying
// it to each page, and saving the updated document.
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
            // Create a PageNumberStamp and set the desired format
            PageNumberStamp pageNumberStamp = new PageNumberStamp
            {
                // Format "{current page} / {total pages}"
                Format = "{0} / {1}"
            };

            // Apply the stamp to each page individually (PageCollection has no AddStamp method)
            foreach (Page page in doc.Pages)
            {
                page.AddStamp(pageNumberStamp);
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with page numbers to '{outputPath}'.");
    }
}