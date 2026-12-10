// Copy Page Graphics to Another PDF Page
//
// Demonstrates loading a PDF, extracting all content operators (graphics, images, text) from page
// 39 and appending them to page 40, then saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Vector graphics), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators; // Required for Operator type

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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            const int sourcePageNumber = 39;
            const int targetPageNumber = 40;

            // Ensure the document has enough pages
            if (doc.Pages.Count < Math.Max(sourcePageNumber, targetPageNumber))
            {
                Console.Error.WriteLine("Document does not contain the required pages.");
                return;
            }

            // Get source and target pages
            Page sourcePage = doc.Pages[sourcePageNumber];
            Page targetPage = doc.Pages[targetPageNumber];

            // Copy all content operators (graphics, images, text, etc.) from source to target.
            // The Operator class does not provide a Clone method in recent Aspose.Pdf versions,
            // so we add the existing operator instances directly. This copies the content
            // without altering the source page because the operator objects are immutable
            // for the purpose of this operation.
            foreach (Operator op in sourcePage.Contents)
            {
                targetPage.Contents.Add(op);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Graphics (content operators) copied from page {39} to page {40} and saved as '{outputPath}'.");
    }
}
