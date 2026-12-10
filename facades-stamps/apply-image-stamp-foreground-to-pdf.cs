// Apply Image Stamp to PDF Pages as Foreground
//
// Demonstrates loading a PDF, creating an ImageStamp with Background set to false, applying it to
// every page, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string stampImagePath = "stamp.png";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampImagePath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImagePath}");
            return;
        }

        // Load the PDF document
        Document pdfDocument = new Document(inputPath);

        // Create an ImageStamp from the Aspose.Pdf.Drawing namespace
        ImageStamp imgStamp = new ImageStamp(stampImagePath)
        {
            // Background = false means the stamp is drawn in the foreground
            Background = false,
            // Optional positioning – here we centre the stamp on each page
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };

        // Apply the stamp to every page in the document
        foreach (Page page in pdfDocument.Pages)
        {
            page.AddStamp(imgStamp);
        }

        // Save the stamped PDF
        pdfDocument.Save(outputPath);

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
