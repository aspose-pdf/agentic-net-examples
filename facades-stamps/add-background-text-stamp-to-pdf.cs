// Add Background Text Stamp to All PDF Pages
//
// Loads a PDF, creates a red Arial text stamp as a background, applies it to every page, and saves
// the stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text; // TextState, FontRepository, etc.

class Program
{
    static void Main()
    {
        const string inputPath = "catalog.pdf";
        const string outputPath = "catalog_bg.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Build a TextState that describes the appearance of the stamp text
        TextState textState = new TextState();
        textState.Font = FontRepository.FindFont("Arial");
        textState.FontSize = 24f;
        // Use Aspose.Pdf.Color for PDF colour; fully qualify to avoid ambiguity with System.Drawing.Color
        textState.ForegroundColor = Aspose.Pdf.Color.Red;

        // Configure the stamp object (background stamp applied to all pages)
        // Fully qualify the Stamp type to avoid the ambiguity between Aspose.Pdf.Facades.Stamp and Aspose.Pdf.Stamp
        Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindTextState(textState);          // bind the text appearance to the stamp
        stamp.SetOrigin(100, 100);               // position of the stamp on each page
        stamp.IsBackground = true;               // place stamp behind existing content
        // By default the stamp is applied to all pages, so no need to set a Pages collection.

        // Apply the stamp to the PDF
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPath);
            pdfStamp.AddStamp(stamp);
            pdfStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
