// Apply Text Stamp to Specific PDF Pages
//
// Creates a temporary PDF with a "Confidential" text stamp and uses PdfFileStamp with a
// Facades.Stamp to overlay that stamp on pages 11‑15 of an existing PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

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
        const string outputPath = "stamped_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // ---------------------------------------------------------------------
        // 1. Create a temporary PDF that contains the visual representation of
        //    the text stamp ("Confidential"). This PDF will be used as the source
        //    for the Facades.Stamp object.
        // ---------------------------------------------------------------------
        MemoryStream stampPdfStream = new MemoryStream();
        using (Document tempDoc = new Document())
        {
            Page tempPage = tempDoc.Pages.Add();
            TextStamp textStamp = new TextStamp("Confidential")
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Center,
                Opacity = 0.5
            };
            // TextState is read‑only – modify the existing instance instead of
            // assigning a new one.
            textStamp.TextState.FontSize = 48;
            textStamp.TextState.FontStyle = FontStyles.Bold;
            textStamp.TextState.ForegroundColor = Color.Gray;

            tempPage.AddStamp(textStamp);
            tempDoc.Save(stampPdfStream);
        }
        stampPdfStream.Position = 0; // reset for reading

        // ---------------------------------------------------------------------
        // 2. Configure the Facades.Stamp that will be applied to the target PDF.
        // ---------------------------------------------------------------------
        Aspose.Pdf.Facades.Stamp overlayStamp = new Aspose.Pdf.Facades.Stamp();
        // Bind the temporary PDF (page 1) as the stamp source.
        overlayStamp.BindPdf(stampPdfStream, 1);
        // Apply the stamp only to pages 11‑15 of the target document.
        overlayStamp.Pages = new[] { 11, 12, 13, 14, 15 };
        // Place the stamp in front of existing content (false = foreground).
        overlayStamp.IsBackground = false;
        // Optional visual tweaks.
        overlayStamp.Opacity = 0.5f;
        overlayStamp.SetOrigin(0, 0); // top‑left corner; adjust as needed.

        // ---------------------------------------------------------------------
        // 3. Load the target PDF with PdfFileStamp, add the prepared stamp, and save.
        // ---------------------------------------------------------------------
        using (PdfFileStamp pdfFileStamp = new PdfFileStamp())
        {
            pdfFileStamp.BindPdf(inputPath);
            pdfFileStamp.AddStamp(overlayStamp);
            pdfFileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
