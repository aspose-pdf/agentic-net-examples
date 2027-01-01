// Add Green Times New Roman Header to PDF
//
// Demonstrates loading a PDF with PdfFileStamp, creating a green Times New Roman header via
// FormattedText with a 12‑point top margin, and saving the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text; // optional, not required for this sample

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

        // Load the source PDF with PdfFileStamp (does not implement IDisposable)
        var stamp = new PdfFileStamp();
        stamp.BindPdf(inputPath);

        // Create FormattedText for the header.
        // Use System.Drawing.Color (fully qualified) to avoid ambiguity with Aspose.Pdf.Color.
        // Use the string‑font overload ("Times New Roman") and the float‑margin overload of AddHeader.
        var header = new FormattedText(
            "Document Header",
            System.Drawing.Color.Green,
            "Times New Roman",
            EncodingType.Winansi,
            false,
            12f);

        // Add the header to each page with a top margin of 12 points.
        stamp.AddHeader(header, 12f);

        // Save the modified PDF.
        stamp.Save(outputPath);
        stamp.Close();

        Console.WriteLine($"Header added and saved to '{outputPath}'.");
    }
}
