// Add Arabic Footer to PDF using PdfFileStamp
//
// Shows how to load an existing PDF, create a FormattedText footer with Arabic text, add it with a
// bottom margin of 10 points, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;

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

        // Bind the existing PDF file to a PdfFileStamp instance
        var stamp = new PdfFileStamp();
        stamp.BindPdf(inputPath);

        // Create the footer text – FormattedText is immutable, all values are set via the constructor
        var footer = new FormattedText(
            "سري",                                 // Arabic text
            System.Drawing.Color.Black,            // Text colour – fully qualified to avoid ambiguity
            Aspose.Pdf.Facades.FontStyle.Helvetica, // Font style from the Facade enum
            EncodingType.Winansi,                  // Encoding
            false,                                 // Do not embed the font (set true if needed)
            12f);                                   // Font size

        // Add the footer with a bottom margin of 10 points
        stamp.AddFooter(footer, 10f);

        // Save the modified PDF
        stamp.Save(outputPath);
        stamp.Close();

        Console.WriteLine($"Footer added and saved to '{outputPath}'.");
    }
}
