// Add Image Stamp with Quality 100 to PDF Pages
//
// Demonstrates loading a PDF, creating an ImageStamp with maximum quality, applying it to every
// page, and saving the result.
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
        const string inputPath = "invoice.pdf";
        const string outputPath = "invoice_q100.pdf";
        const string stampImage = "stamp.png"; // path to the image to be stamped

        // Verify required files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampImage))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImage}");
            return;
        }

        try
        {
            // Load the source PDF using the core Document API
            Document pdf = new Document(inputPath);

            // Create an ImageStamp from Aspose.Pdf.Drawing, set quality to 100 (maximum)
            ImageStamp imgStamp = new ImageStamp(stampImage)
            {
                Quality = 100,
                // Optional: position the stamp – here we centre it on each page
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            // Apply the stamp to every page in the document
            foreach (Page page in pdf.Pages)
            {
                page.AddStamp(imgStamp);
            }

            // Save the modified PDF
            pdf.Save(outputPath);

            Console.WriteLine($"Image stamp applied with quality 100. Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
