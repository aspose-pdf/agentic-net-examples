// Convert PDF to PPTX with Slides as Images
//
// Demonstrates converting a PDF file to a PPTX presentation where each slide is rendered as an
// image using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "contract.pdf";
        const string outputPath = "contract_images.pptx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPath))
            {
                // Configure PPTX save options: render each slide as an image
                PptxSaveOptions pptxOpts = new PptxSaveOptions
                {
                    SlidesAsImages = true
                };

                // Save the PDF as a PPTX file using the specified options
                pdfDoc.Save(outputPath, pptxOpts);
            }

            Console.WriteLine($"Conversion completed: '{outputPath}'");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}