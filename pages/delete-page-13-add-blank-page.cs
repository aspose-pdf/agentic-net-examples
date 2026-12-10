// Delete Page 13 and Append a Blank Page
//
// Demonstrates loading a PDF with Aspose.Pdf, removing page 13 if it exists, adding a new blank
// page at the end, and saving the result as a new file.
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
        const string outputPath = "DeleteAdd13.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Delete page 13 if it exists (pages are 1‑based)
            if (doc.Pages.Count >= 13)
            {
                doc.Pages.Delete(13);
            }
            else
            {
                Console.WriteLine("Document has fewer than 13 pages; no deletion performed.");
            }

            // Add a new blank page at the end of the document
            doc.Pages.Add();

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}