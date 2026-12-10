// Rotate Text Stamp on Specific PDF Page
//
// Demonstrates loading a PDF with PdfFileStamp, creating a text stamp, rotating it 210° on page 25,
// and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text; // <-- added for TextState, FontRepository, Color

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string outputPdf = "rotated_stamp.pdf";
        const int    pageIndex = 25;      // 1‑based page number
        const int    rotation  = 210;     // degrees

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Create the stamp that will be applied.
        // Here we use a simple text stamp; you can replace the BindTextState call
        // with BindPdf, BindImage, etc., depending on the desired stamp content.
        var stamp = new Aspose.Pdf.Facades.Stamp();
        // Bind a text state (the actual stamp content).
        stamp.BindTextState(new TextState("Sample Stamp")
        {
            Font = FontRepository.FindFont("Helvetica"),
            FontSize = 12,
            ForegroundColor = Color.Black
        });
        // Rotate the stamp.
        stamp.Rotation = rotation; // degrees
        // Position the stamp (optional – defaults to (0,0)).
        stamp.SetOrigin(100, 100);
        // Apply the stamp only to the required page.
        stamp.Pages = new[] { pageIndex };
        // Place the stamp in front of existing content (false = foreground).
        stamp.IsBackground = false;

        // Apply the stamp to the document.
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPdf);
            fileStamp.AddStamp(stamp); // single‑argument overload
            fileStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamp rotated {rotation}° on page {pageIndex} and saved to '{outputPdf}'.");
    }
}
