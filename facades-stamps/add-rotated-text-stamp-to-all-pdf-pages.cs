// Add Rotated Text Stamp to All PDF Pages
//
// Shows how to load a PDF, create a formatted text stamp, rotate it 15 degrees, apply it to every
// page, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "report.pdf";
        const string outputPath = "report_rot15.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Build formatted text for the stamp (red, bold, 24pt)
        var formatted = new FormattedText(
            "Sample Text",
            System.Drawing.Color.Red,
            Aspose.Pdf.Facades.FontStyle.HelveticaBold,
            EncodingType.Winansi,
            false,
            24);

        // Create a Stamp, bind the formatted text and set rotation
        var stamp = new Stamp();
        stamp.BindLogo(formatted);
        // Rotate 15 degrees around the stamp centre (property name in current API)
        stamp.Rotation = 15f;

        // Apply the stamp to all pages using PdfFileStamp facade
        var pdfStamp = new PdfFileStamp();
        pdfStamp.BindPdf(inputPath);
        pdfStamp.AddStamp(stamp); // applies to every page by default
        pdfStamp.Save(outputPath);
        pdfStamp.Close();

        Console.WriteLine($"Saved rotated text stamp PDF to '{outputPath}'.");
    }
}