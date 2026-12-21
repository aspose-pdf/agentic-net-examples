// Convert PDF to PPTX with Slides as Images
//
// Demonstrates how to convert a PDF file to a PPTX presentation where each slide is rendered as an
// image using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // All SaveOptions classes are in this namespace

class Program
{
    static void Main()
    {
        const string inputPath  = "agenda.pdf";
        const string outputPath = "agenda_images.pptx";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Configure PPTX save options: render each slide as an image
            PptxSaveOptions pptxOpts = new PptxSaveOptions
            {
                SlidesAsImages = true
            };

            // Save the PDF as a PPTX using the specified options
            pdfDoc.Save(outputPath, pptxOpts);
        }

        Console.WriteLine($"Conversion completed: '{outputPath}'");
    }
}