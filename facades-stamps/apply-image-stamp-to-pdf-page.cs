// Apply Image Stamp to Specific PDF Page
//
// Shows how to load a PDF with PdfFileStamp, create an image stamp sized 50x150 points, place it on
// page 9, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string stampImagePath = "stamp.png";
        const string outputPdfPath = "output.pdf";

        // Verify required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(stampImagePath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImagePath}");
            return;
        }

        // PdfFileStamp implements IDisposable – wrap it in a using block
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            // Load the source PDF
            pdfStamp.BindPdf(inputPdfPath);

            // Create a Facades stamp and bind the image
            Stamp stamp = new Stamp();
            stamp.BindImage(stampImagePath);

            // Set the desired size (width x height) in points
            stamp.SetImageSize(50, 150); // 50 points wide, 150 points tall

            // Position the stamp (top‑left corner of the page)
            stamp.SetOrigin(0, 0);

            // Apply the stamp to page 9
            stamp.PageNumber = 9; // or stamp.Pages = new int[] { 9 };

            // Add the stamp to the PDF
            pdfStamp.AddStamp(stamp);

            // Save the modified PDF
            pdfStamp.Save(outputPdfPath);
        }

        Console.WriteLine($"Stamp applied and saved to '{outputPdfPath}'.");
    }
}
