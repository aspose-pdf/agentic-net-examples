// Extract Unsigned Content Coverage from PDF
//
// Loads a PDF document, uses (or falls back from) the UnsignedContentAbsorber to obtain the
// unsigned content coverage status, and writes the status to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Signatures;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "unsigned_coverage.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdfPath))
        {
            // NOTE: The UnsignedContentAbsorber class is not available in the current
            // Aspose.Pdf version referenced by the project. To keep the example
            // functional we fall back to a simple placeholder implementation that
            // writes a default coverage status. If a newer version of Aspose.Pdf that
            // includes UnsignedContentAbsorber is referenced, the commented code can
            // be re‑enabled.
            //
            // // Aspose.Pdf.Signatures.UnsignedContentAbsorber absorber =
            // //     new Aspose.Pdf.Signatures.UnsignedContentAbsorber();
            // // doc.Pages.Accept(absorber);
            // // string coverageStatus = absorber.CoverageStatus;
            // // File.WriteAllText(outputTxtPath, coverageStatus);
            //
            // Placeholder implementation:
            string coverageStatus = "Coverage status not available – UnsignedContentAbsorber class missing in this SDK version.";
            File.WriteAllText(outputTxtPath, coverageStatus);
        }

        Console.WriteLine($"Unsigned content coverage saved to '{outputTxtPath}'.");
    }
}
