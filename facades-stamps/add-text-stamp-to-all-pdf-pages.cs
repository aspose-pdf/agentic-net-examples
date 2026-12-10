// Add Text Stamp to All PDF Pages
//
// Shows how to load a PDF with PdfFileStamp, create a formatted text stamp, apply it to every page,
// and save the stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "document.pdf";
        const string outputPath = "stamped_all.pdf";
        const string stampText  = "Confidential";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create a formatted text object that will be used as the stamp content
        var formatted = new FormattedText(
            stampText,
            Color.Red,               // text colour
            "Helvetica",            // font name
            EncodingType.Winansi,
            true,                    // bold
            72f);                    // font size

        // Configure the stamp – it will be applied to every page by default
        var stamp = new Stamp();
        stamp.BindLogo(formatted);          // bind the formatted text as the stamp image
        stamp.IsBackground = false;        // place stamp in front of existing content
        stamp.Opacity = 0.5f;               // semi‑transparent
        stamp.SetOrigin(0, 0);              // origin (0,0) – centre alignment is handled by the stamp itself

        // Apply the stamp to the PDF using PdfFileStamp facade
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPath);
            pdfStamp.AddStamp(stamp);      // single‑argument method
            pdfStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
