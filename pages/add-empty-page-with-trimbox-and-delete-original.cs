// Add Empty Page with TrimBox from Page 30 and Delete Original
//
// Shows how to copy the TrimBox from page 30 to a newly added empty page at the end of a PDF, then
// remove the original page 30 and save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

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

        // Load the PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least 30 pages (1‑based indexing)
            if (doc.Pages.Count < 30)
            {
                Console.Error.WriteLine("Document contains fewer than 30 pages.");
                return;
            }

            // Capture the TrimBox from page 30
            Aspose.Pdf.Rectangle trimBox = doc.Pages[30].TrimBox;

            // Add an empty page at the end of the document
            Page newPage = doc.Pages.Add();

            // Assign the captured TrimBox to the new page
            newPage.TrimBox = trimBox;

            // Delete the original page 30
            doc.Pages.Delete(30);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}