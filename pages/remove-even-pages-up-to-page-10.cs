// Remove Even Pages up to Page 10 from PDF
//
// Shows how to load a PDF with Aspose.Pdf, delete every even-numbered page up to page 10, and save
// the modified document.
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
        const string outputPath = "EvenPagesRemoved.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Delete even-numbered pages up to page 10.
            // Deleting in descending order prevents index shifting.
            for (int pageNumber = 10; pageNumber >= 2; pageNumber -= 2)
            {
                if (pageNumber <= doc.Pages.Count) // ensure the page exists
                {
                    doc.Pages.Delete(pageNumber);
                }
            }

            // Save the modified document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF without even pages up to 10: {outputPath}");
    }
}