// Add Green Helvetica Header to PDF using PdfFileStamp
//
// Shows how to bind a PDF with PdfFileStamp, create a green Helvetica header via FormattedText, add
// it with a 10‑point top margin, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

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

        // Bind the source PDF to a PdfFileStamp facade
        var fileStamp = new PdfFileStamp();
        fileStamp.BindPdf(inputPath);

        // Build the header text: green Helvetica, 12 pt
        var header = new FormattedText(
            "Document Header",                     // text
            System.Drawing.Color.Green,             // System.Drawing.Color (fully qualified to avoid ambiguity)
            FontStyle.Helvetica,                    // Aspose.Pdf.Facades.FontStyle
            EncodingType.Winansi,                    // Aspose.Pdf.Facades.EncodingType
            false,                                   // embed font?
            12);                                     // font size (float)

        // Add the header with a top margin of 10 points
        fileStamp.AddHeader(header, 10f);

        // Save the modified PDF
        fileStamp.Save(outputPath);
        fileStamp.Close();

        Console.WriteLine($"Header added and saved to '{outputPath}'.");
    }
}
