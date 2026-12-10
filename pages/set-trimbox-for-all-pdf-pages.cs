// Set TrimBox for All PDF Pages
//
// Loads a PDF, assigns a TrimBox rectangle of 0,0,400,600 to each page, and saves the modified
// document.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;                     // Core PDF API
using Aspose.Pdf.Drawing;            // For Rectangle (if needed, but we will fully qualify)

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
            // Aspose.Pdf uses 1‑based page indexing
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                // Assign TrimBox rectangle (llx, lly, urx, ury)
                page.TrimBox = new Aspose.Pdf.Rectangle(0, 0, 400, 600);
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"TrimBox applied and saved to '{outputPath}'.");
    }
}