// Load a PDF, set document.Direction to RTL, enable document.DisplayDocTitle, and save as
// RTLTitle.pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "RTLTitle.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set the reading order to right‑to‑left (R2L)
            doc.Direction = Direction.R2L;

            // Instruct PDF viewers to display the document title from metadata
            doc.DisplayDocTitle = true;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved RTL PDF with title display to '{outputPath}'.");
    }
}
