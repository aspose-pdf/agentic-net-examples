// Add Navy Header to PDF with PdfFileStamp
//
// Shows how to load a PDF, create a navy-colored formatted text header, add it to each page with a
// top margin, and save the updated document using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades; // FormattedText, EncodingType, PdfFileStamp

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

        // Load the PDF and prepare a stamp operation
        using (var stamp = new PdfFileStamp())
        {
            // Bind the source PDF file
            stamp.BindPdf(inputPath);

            // Create formatted text for the header.
            // Use the string‑font overload to avoid the ambiguous FontStyle enum.
            var header = new FormattedText(
                "Document Header",                 // header content
                System.Drawing.Color.Navy,          // colour (fully qualified)
                "Helvetica",                       // font name (string overload)
                EncodingType.Winansi,               // encoding
                false,                              // embed flag
                12f);                               // font size

            // Add the header to each page with a top margin of 18 points.
            stamp.AddHeader(header, 18f);

            // Save the modified PDF
            stamp.Save(outputPath);
        }

        Console.WriteLine($"Header added and saved to '{outputPath}'.");
    }
}