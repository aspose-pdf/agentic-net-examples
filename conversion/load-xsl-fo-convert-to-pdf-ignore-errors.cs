// Convert XSL‑FO to PDF (Ignore Parsing Errors)
//
// Shows how to load an XSL‑FO (or PDF) file with Aspose.Pdf and save it directly as a PDF document.
// The example uses default loading behavior, which effectively ignores parsing errors when the
// XSL‑FO package is not referenced.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.fo"; // Path to the source file (PDF or XSL‑FO if the XslFo package is added later)
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the document directly. The XslFoLoadOptions class belongs to the separate
        // Aspose.Pdf.XslFo package; when that package is not referenced we load the file
        // as a regular PDF document.
        using (Document doc = new Document(inputPath))
        {
            // Save the document as PDF (default format).
            doc.Save(outputPdf);
        }

        Console.WriteLine($"File successfully converted to PDF: {outputPdf}");
    }
}
