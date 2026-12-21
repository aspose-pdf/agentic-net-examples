// Convert PDF to PPTX using Aspose.Pdf
//
// Shows how to load a PDF document with Aspose.Pdf and save it as a PowerPoint PPTX file using the
// default PptxSaveOptions.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "contract.pdf";
        const string outputPath = "contract.pptx";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Create default PPTX save options (no custom settings required)
                PptxSaveOptions pptxOptions = new PptxSaveOptions();

                // Save the document as PPTX using the options
                doc.Save(outputPath, pptxOptions);
            }

            Console.WriteLine($"PDF successfully converted to PPTX: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Conversion failed: {ex.Message}");
        }
    }
}