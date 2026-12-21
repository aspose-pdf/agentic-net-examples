// Convert PDF to DOCX with Enhanced Flow and Bullet Recognition
//
// Demonstrates how to load a PDF file and save it as a DOCX document using Aspose.Pdf with enhanced
// flow mode, bullet recognition, and custom proximity settings.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.docx";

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
                // Set up DOCX save options with the required configuration
                DocSaveOptions saveOptions = new DocSaveOptions
                {
                    Format = DocSaveOptions.DocFormat.DocX,
                    Mode = DocSaveOptions.RecognitionMode.EnhancedFlow,
                    RecognizeBullets = true,
                    // Float literal required for RelativeHorizontalProximity
                    RelativeHorizontalProximity = 0.8f
                };

                // Save the PDF as DOCX using the specified options
                pdfDoc.Save(outputPath, saveOptions);
            }

            Console.WriteLine($"PDF successfully converted to DOCX: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Conversion failed: {ex.Message}");
        }
    }
}
