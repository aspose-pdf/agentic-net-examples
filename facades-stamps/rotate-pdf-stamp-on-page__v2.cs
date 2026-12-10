// Rotate and Apply PDF Stamp on Specific Page
//
// Shows how to load a PDF, bind a single‑page stamp PDF, rotate the stamp by 300°, apply it only to
// page 27, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";   // source PDF
        const string stampPdf  = "stamp.pdf";   // PDF (single‑page) to use as the stamp
        const string outputPdf = "output.pdf";  // result PDF
        const int    pageNum   = 27;            // target page (1‑based)
        const float  rotation  = 300f;          // rotation angle in degrees (float required by API)

        // Verify files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampPdf))
        {
            Console.Error.WriteLine($"Stamp file not found: {stampPdf}");
            return;
        }

        // Create the stamp object and configure it
        var stamp = new Aspose.Pdf.Facades.Stamp();
        // Bind the first page of the stamp PDF (or the only page) as the stamp content
        stamp.BindPdf(stampPdf, 1);
        // Apply the stamp only to the desired page of the target document
        stamp.Pages = new[] { pageNum };
        // Rotate the stamp by the required angle (degrees)
        stamp.Rotation = rotation; // now a float, matches the property type
        // Optional: set the position of the stamp (origin is lower‑left corner)
        // stamp.SetOrigin(0, 0);

        // Apply the stamp using PdfFileStamp
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPdf);
            pdfStamp.AddStamp(stamp);   // single‑argument overload
            pdfStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamp applied (rotated {rotation}°) on page {pageNum} and saved to '{outputPdf}'.");
    }
}
