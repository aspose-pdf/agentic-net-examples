using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "target.pdf";
        const string outputPdfPath = "combinedSel.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // ------------------------------------------------------------
        // 1. Create a formatted text stamp (FormattedText) and add it to the PDF
        // ------------------------------------------------------------
        var formatted = new FormattedText(
            "Confidential",                     // text
            System.Drawing.Color.Black,          // System.Drawing.Color – fully qualified to avoid ambiguity
            Aspose.Pdf.Facades.FontStyle.Helvetica, // FontStyle from Facades – fully qualified
            Aspose.Pdf.Facades.EncodingType.Winansi, // EncodingType – fully qualified
            false,                               // isBold
            12f);                                // font size

        // Use the fully‑qualified Stamp type from Aspose.Pdf.Facades to avoid conflict with Aspose.Pdf.Stamp
        var textStamp = new Aspose.Pdf.Facades.Stamp();
        textStamp.BindLogo(formatted);
        textStamp.SetOrigin(10, 10);            // position (lower‑left corner) on each page
        textStamp.IsBackground = true;         // place behind existing content (optional)
        // Example of limiting to selected pages (uncomment if needed):
        // textStamp.Pages = new[] { 1, 3, 5 };

        // ------------------------------------------------------------
        // 2. Bind the target PDF, apply the stamp and add page numbers
        // ------------------------------------------------------------
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPdfPath);
            pdfStamp.AddStamp(textStamp);      // add the formatted text stamp

            // Add page numbers – "{0}" is replaced with the current page number.
            pdfStamp.AddPageNumber("{0}", 1);

            pdfStamp.Save(outputPdfPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdfPath}'.");
    }
}
