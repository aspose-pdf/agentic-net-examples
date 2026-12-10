// Apply a Half-Width Text Stamp to Page 19 of a PDF
//
// Loads a PDF, calculates half of the width of page 19, creates a text stamp of that size, and
// applies it to page 19 using PdfFileStamp.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for Color (fully qualified where needed)
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "stamped_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF to obtain page dimensions
        Document doc = new Document(inputPath);
        if (doc.Pages.Count < 19)
        {
            Console.Error.WriteLine("The document does not contain page 19.");
            return;
        }

        // Width of page 19
        double pageWidth = doc.Pages[19].PageInfo.Width;
        // Desired stamp size – half of the page width (height set equal for this example)
        float stampWidth = (float)(pageWidth / 2.0);
        float stampHeight = stampWidth; // square stamp for simplicity

        // Build the text that will appear on the stamp using FormattedText
        // Fully qualify the ambiguous types: Color and FontStyle
        FormattedText formatted = new FormattedText(
            "Sample Stamp",
            System.Drawing.Color.Black,
            Aspose.Pdf.Facades.FontStyle.Helvetica,
            EncodingType.Winansi,
            false,
            12);

        // Create a Facades Stamp, bind the FormattedText, and set its size & target page
        Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindLogo(formatted);                     // bind the text as the stamp content
        stamp.SetImageSize(stampWidth, stampHeight);   // set the visual size of the stamp
        stamp.Pages = new[] { 19 };                    // apply only to page 19
        stamp.IsBackground = false;                   // place stamp in front of existing content

        // Apply the stamp using PdfFileStamp
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPath);   // bind the source PDF
            pdfStamp.AddStamp(stamp);      // add the prepared stamp (single argument)
            pdfStamp.Save(outputPath);     // save the stamped PDF
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
