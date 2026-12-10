// Stamp PDF with Page from Another PDF at Specific Origin
//
// Demonstrates how to use Aspose.Pdf.Facades to bind a source PDF page as a stamp, set its origin
// coordinates, apply it to all pages of a target PDF, and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string targetPdf = "input.pdf";          // PDF to be stamped
        const string stampPdf  = "stampSource.pdf";    // PDF containing the stamp page
        const string outputPdf = "originPage3.pdf";    // Result file

        if (!File.Exists(targetPdf))
        {
            Console.Error.WriteLine($"Target PDF not found: {targetPdf}");
            return;
        }
        if (!File.Exists(stampPdf))
        {
            Console.Error.WriteLine($"Stamp source PDF not found: {stampPdf}");
            return;
        }

        // PdfFileStamp implements IDisposable; ensure deterministic disposal
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            // Bind the PDF that will receive the stamp
            pdfStamp.BindPdf(targetPdf);

            // Create a Stamp object that represents the content to be stamped
            Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
            // Bind page 3 of the stamp source PDF as the stamp content
            stamp.BindPdf(stampPdf, 3);
            // Set the lower‑left corner of the stamp on each page
            stamp.SetOrigin(100, 100);
            // By default the stamp is applied to all pages; no need to set Pages explicitly

            // Apply the stamp and save the result
            pdfStamp.AddStamp(stamp);
            pdfStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
