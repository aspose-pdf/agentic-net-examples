// Add Maroon Verdana Footer to PDF with PdfFileStamp
//
// Demonstrates loading a PDF, creating a FormattedText footer in maroon Verdana, adding it with a
// bottom margin, and saving the result using the PdfFileStamp facade.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

using System;
using System.IO;
using System.Drawing; // needed for System.Drawing.Color
using Aspose.Pdf;
using Aspose.Pdf.Facades; // FormattedText, FontStyle, EncodingType live here

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string footerText = "Confidential";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Bind the PdfFileStamp facade to the loaded document
        PdfFileStamp stamp = new PdfFileStamp(doc);

        // Build FormattedText – use the overload that accepts a font‑name string.
        // System.Drawing.Color must be fully qualified because Aspose.Pdf also defines a Color type.
        FormattedText ft = new FormattedText(
            footerText,                     // text
            System.Drawing.Color.Maroon,   // text colour (System.Drawing.Color)
            "Verdana",                    // font name (string overload)
            EncodingType.Winansi,          // encoding enum from Aspose.Pdf.Facades
            false,                         // embed the font?
            12f);                          // font size

        // Add the footer with a bottom margin of 22 points
        stamp.AddFooter(ft, 22f);

        // Save the modified PDF
        stamp.Save(outputPath);
        stamp.Close();

        Console.WriteLine($"Footer added and saved to '{outputPath}'.");
    }
}
