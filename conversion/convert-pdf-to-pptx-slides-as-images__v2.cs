// Convert PDF to PPTX with Slides as Images
//
// Demonstrates how to convert a PDF file to a PPTX presentation where each slide is rendered as an
// image using Aspose.Pdf's PptxSaveOptions.
//
// Aspose.PDF for .NET 26.11.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "agenda.pdf";
        const string outputPath = "agenda_images.pptx";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Convert each PDF page to an image slide in the PPTX
                PptxSaveOptions pptxOptions = new PptxSaveOptions
                {
                    SlidesAsImages = true
                };

                doc.Save(outputPath, pptxOptions);
            }

            Console.WriteLine($"Conversion completed: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}