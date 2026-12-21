// Convert PDF to PPTX with Aspose.Pdf
//
// Demonstrates loading a PDF document and saving it as a PowerPoint (PPTX) file using the default
// PptxSaveOptions in Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "overview.pdf";
        const string outputPath = "overview.pptx";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPath))
            {
                // Use default PPTX save options
                PptxSaveOptions pptxOptions = new PptxSaveOptions();

                // Save as PPTX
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