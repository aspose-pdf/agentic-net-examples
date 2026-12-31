// Convert PDF Pages 2‑3 to BMP Images with Font Substitution
//
// Demonstrates loading a PDF, configuring font substitution, binding it to a PdfConverter, and
// converting pages 2 and 3 to BMP images using a specified resolution.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "Images";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputDir);

        // Configure font substitution (replace missing fonts with Arial)
        // Use SimpleFontSubstitution which is available in all supported versions.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("MissingFont", "Arial"));

        // Load the PDF document (needed for page count and device processing)
        Document pdfDocument = new Document(inputPdf);

        // Initialize the PdfConverter facade and bind the document
        PdfConverter converter = new PdfConverter();
        converter.BindPdf(pdfDocument);

        // Set the page range we are interested in (pages 2‑3)
        converter.StartPage = 2;
        converter.EndPage   = 3;
        // Set a reasonable resolution for image conversion
        converter.Resolution = new Resolution(150);
        // Perform the conversion preparation step (required before using device classes)
        converter.DoConvert();

        // Convert the selected pages to BMP images using BmpDevice (cross‑platform, no System.Drawing)
        for (int pageNumber = converter.StartPage; pageNumber <= converter.EndPage; pageNumber++)
        {
            string outputPath = Path.Combine(outputDir, $"Page_{pageNumber}.bmp");
            using (FileStream fs = new FileStream(outputPath, FileMode.Create))
            {
                // BmpDevice respects the resolution set on the converter
                BmpDevice bmpDevice = new BmpDevice(converter.Resolution);
                bmpDevice.Process(pdfDocument.Pages[pageNumber], fs);
            }
        }

        // Release resources held by the converter
        converter.Close();
    }
}
