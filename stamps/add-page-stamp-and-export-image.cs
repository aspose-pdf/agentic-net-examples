// Add Page Stamp to PDF and Export as Image
//
// Demonstrates loading a PDF, applying a PdfPageStamp to page 9 with custom height and background
// settings, saving the modified document, and rendering the stamped page to a PNG image.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices; // for PngDevice

class Program
{
    static void Main()
    {
        const string inputPdfPath   = "input.pdf";
        const string outputPdfPath  = "output.pdf";
        const string stampImagePath = "stamp.png";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Page indices are 1‑based; ensure page 9 exists
            if (doc.Pages.Count < 9)
            {
                Console.Error.WriteLine("The document has fewer than 9 pages.");
                return;
            }

            // Create a PdfPageStamp that uses page 9 as the source page object
            PdfPageStamp pageStamp = new PdfPageStamp(doc.Pages[9]);

            // Configure the stamp
            pageStamp.Height     = 200;   // example height; adjust as needed
            pageStamp.Background = true; // draw behind existing content

            // Add the stamp to page 9 (the same page in this example)
            doc.Pages[9].AddStamp(pageStamp);

            // Save the modified PDF
            doc.Save(outputPdfPath);

            // Extract the visual representation of the stamped page as an image.
            // Use the core PngDevice (no Facades) to render page 9 to a PNG file.
            using (FileStream imgStream = new FileStream(stampImagePath, FileMode.Create, FileAccess.Write))
            {
                // You can specify a resolution if needed, e.g., new Resolution(300)
                PngDevice pngDevice = new PngDevice();
                pngDevice.Process(doc.Pages[9], imgStream);
            }
        }

        Console.WriteLine($"Modified PDF saved to '{outputPdfPath}'.");
        Console.WriteLine($"Stamp image extracted to '{stampImagePath}'.");
    }
}
