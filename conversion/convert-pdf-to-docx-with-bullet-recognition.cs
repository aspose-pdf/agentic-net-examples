// Convert PDF to DOCX with Bullet Recognition
//
// Demonstrates loading a PDF with Aspose.Pdf, configuring DocSaveOptions to output DOCX format, and
// enabling bullet list recognition during the conversion.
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
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Configure DOCX save options
                DocSaveOptions saveOptions = new DocSaveOptions
                {
                    // Specify DOCX format
                    Format = DocSaveOptions.DocFormat.DocX,
                    // Enable bullet list recognition
                    RecognizeBullets = true
                };

                // Save the document as DOCX using the explicit options
                doc.Save(outputPath, saveOptions);
            }

            Console.WriteLine($"PDF successfully converted to DOCX: '{outputPath}'");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Conversion failed: {ex.Message}");
        }
    }
}