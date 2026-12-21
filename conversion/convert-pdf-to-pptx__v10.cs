// Convert PDF to PPTX with Aspose.Pdf
//
// Demonstrates how to load a PDF file and save it as a PowerPoint PPTX presentation using
// Aspose.Pdf's default PptxSaveOptions.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "proposal.pdf";
        const string outputPath = "proposal.pptx";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Default options for PPTX conversion
                PptxSaveOptions pptxOptions = new PptxSaveOptions();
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