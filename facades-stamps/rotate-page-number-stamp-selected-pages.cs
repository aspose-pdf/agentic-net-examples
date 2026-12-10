// Rotate Page Number Stamp on Selected PDF Pages
//
// Shows how to bind a PDF, create a text stamp, rotate it 90° and apply it only to specific pages
// before saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "numRotatedSel.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the source PDF to the PdfFileStamp facade
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPath);

            // Pages on which the page‑number stamp should appear
            int[] pagesToRotate = { 1, 3, 5 };
            foreach (int pageNumber in pagesToRotate)
            {
                // Build the text that will appear on the page (e.g. "Page 1")
                string pageText = $"Page {pageNumber}";

                // Create a FormattedText object – this is the content of the stamp.
                var formatted = new Aspose.Pdf.Facades.FormattedText(
                    pageText,
                    System.Drawing.Color.Black,
                    FontStyle.Helvetica,
                    EncodingType.Winansi,
                    false,
                    12f);

                // Configure the Facades stamp.
                Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
                stamp.BindLogo(formatted);               // bind the text
                stamp.SetOrigin(0, 0);                    // position (bottom‑left corner)
                stamp.Rotation = 90;                      // rotate 90° clockwise
                stamp.IsBackground = false;               // stamp on top of existing content
                stamp.Pages = new[] { pageNumber };       // apply only to the current page

                // Add the stamp to the document.
                pdfStamp.AddStamp(stamp);
            }

            // Save the modified PDF.
            pdfStamp.Save(outputPath);
        }
    }
}
