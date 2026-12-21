// Convert RTF to PDF using Aspose.Pdf
//
// Shows how to load an RTF document with RtfLoadOptions and save it as a PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string rtfPath = "input.rtf";
        const string pdfPath = "output.pdf";

        // Verify the RTF source file exists
        if (!File.Exists(rtfPath))
        {
            Console.Error.WriteLine($"RTF file not found: {rtfPath}");
            return;
        }

        // Load the RTF document using RtfLoadOptions
        RtfLoadOptions loadOptions = new RtfLoadOptions();

        // Wrap the Document in a using block for deterministic disposal
        using (Document doc = new Document(rtfPath, loadOptions))
        {
            // Save the loaded document as PDF (default format)
            doc.Save(pdfPath);
        }

        Console.WriteLine($"RTF successfully converted to PDF: {pdfPath}");
    }
}