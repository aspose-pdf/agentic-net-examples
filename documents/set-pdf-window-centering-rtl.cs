// Load a PDF, set document.CenterWindow true and document.Direction RTL, then save as
// CenteredRTL.pdf.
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
        const string outputPath = "CenteredRTL.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF, modify window settings, and save.
        using (Document doc = new Document(inputPath))
        {
            doc.CenterWindow = true;                 // Open the PDF with the window centered.
            doc.Direction = Direction.R2L;           // Right‑to‑left reading direction (enum values are L2R and R2L).
            doc.Save(outputPath);                    // Save as a regular PDF.
        }

        Console.WriteLine($"Saved PDF with centered window and RTL direction to '{outputPath}'.");
    }
}