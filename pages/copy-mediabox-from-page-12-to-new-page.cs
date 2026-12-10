// Copy MediaBox from Page 12 to a New Empty PDF Page
//
// Loads an existing PDF, adds an empty page, copies the MediaBox rectangle from page 12 to the new
// page, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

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

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the source document has at least 12 pages
            if (doc.Pages.Count < 12)
            {
                Console.Error.WriteLine("The document does not contain page 12.");
                return;
            }

            // Append a new empty page at the end of the document
            Page newPage = doc.Pages.Add();

            // Get page 12 (1‑based indexing)
            Page sourcePage = doc.Pages[12];

            // Copy the MediaBox rectangle from page 12 to the new page
            // Create a new Rectangle instance to avoid sharing the same object reference
            newPage.MediaBox = new Rectangle(
                sourcePage.MediaBox.LLX,
                sourcePage.MediaBox.LLY,
                sourcePage.MediaBox.URX,
                sourcePage.MediaBox.URY);

            // Save the modified PDF; the using block keeps the Document alive until Save completes
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}