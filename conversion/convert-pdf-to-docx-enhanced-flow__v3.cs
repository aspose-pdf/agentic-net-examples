// Convert PDF to DOCX with Enhanced Flow and Bullet Recognition
//
// Demonstrates loading a PDF with Aspose.Pdf, configuring DocSaveOptions for DOCX format, enhanced
// flow mode, and bullet detection, then saving the result as a DOCX file.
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

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPath))
            {
                // Configure DOCX save options as required
                DocSaveOptions saveOpts = new DocSaveOptions
                {
                    // Output format: DOCX
                    Format = DocSaveOptions.DocFormat.DocX,
                    // Use the enhanced flow recognition mode
                    Mode = DocSaveOptions.RecognitionMode.EnhancedFlow,
                    // Enable bullet list detection
                    RecognizeBullets = true
                };

                // Save the PDF as DOCX using the explicit save options
                pdfDoc.Save(outputPath, saveOpts);
            }

            Console.WriteLine($"PDF successfully converted to DOCX: '{outputPath}'");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}