// Rotate and Apply PDF Stamp on Specific Page
//
// Shows how to load a PDF, bind a stamp PDF, rotate the stamp 240 degrees, apply it only to page
// 26, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string stampPdf = "stamp.pdf";
        const string outputPdf = "output.pdf";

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

        // Configure the stamp
        Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
        // Use the first page of the stamp PDF as the stamp content
        stamp.BindPdf(stampPdf, 1);
        // Apply the stamp only to page 26 of the target document
        stamp.Pages = new[] { 26 };
        // Rotate the stamp 240 degrees
        stamp.Rotation = 240;
        // (Optional) you can set other properties such as IsBackground, Opacity, SetOrigin, etc.

        // Apply the stamp to the source PDF
        using (PdfFileStamp pdfStamper = new PdfFileStamp())
        {
            pdfStamper.BindPdf(inputPdf);
            pdfStamper.AddStamp(stamp); // single‑argument overload
            pdfStamper.Save(outputPdf);
        }

        Console.WriteLine($"Stamp applied and saved to '{outputPdf}'.");
    }
}