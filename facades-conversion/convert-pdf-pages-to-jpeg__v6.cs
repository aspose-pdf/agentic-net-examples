// Convert PDF Pages to JPEG Images using PdfConverter
//
// Demonstrates loading a PDF with PdfConverter, configuring page range and resolution, and
// extracting each page as a JPEG image.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // Resolution lives here in recent versions
using System.Drawing.Imaging; // ImageFormat

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputDir = "Images";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputDir);

        // PdfConverter implements IDisposable, so wrap it in a using block
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the PDF file directly (no need for a Document instance)
            converter.BindPdf(inputPath);

            // Optional: define the page range and resolution
            converter.StartPage = 1;
            // Use the document's page count – we can obtain it via a temporary Document
            using (Document tempDoc = new Document(inputPath))
            {
                converter.EndPage = tempDoc.Pages.Count;
            }
            // Resolution class resides in Aspose.Pdf.Devices namespace in recent versions
            converter.Resolution = new Aspose.Pdf.Devices.Resolution(150);

            // Prepare the conversion
            converter.DoConvert();

            int pageNumber = 1;
            // Iterate through all generated images
            while (converter.HasNextImage())
            {
                // Fully qualify System.IO.Path to avoid conflict with Aspose.Pdf.Drawing.Path
                string outPath = System.IO.Path.Combine(outputDir, $"Page_{pageNumber}.jpg");
                // Use System.Drawing.Imaging.ImageFormat for the JPEG format
                converter.GetNextImage(outPath, ImageFormat.Jpeg);
                pageNumber++;
            }
        }

        Console.WriteLine("PDF to JPEG conversion completed.");
    }
}
