using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths – adjust as needed
        const string inputPdfPath  = "input.pdf";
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

        // Use PdfFileStamp inside a using block so resources are released automatically
        using (var pdfStamp = new PdfFileStamp())
        {
            // Bind the source PDF
            pdfStamp.BindPdf(inputPdfPath);

            // Create a stamp and bind the image to it
            var stamp = new Stamp();
            stamp.BindImage(stampImagePath);

            // Set rotation (in degrees) and target page number
            stamp.Rotation   = 120; // rotate 120 degrees
            stamp.PageNumber = 22;  // apply to page 22

            // Add the configured stamp to the PDF
            pdfStamp.AddStamp(stamp);

            // Save the modified PDF
            pdfStamp.Save(outputPdfPath);
        }

        Console.WriteLine($"Stamp applied and saved to '{outputPdfPath}'.");
    }
}
