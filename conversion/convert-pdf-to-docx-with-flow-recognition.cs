// Convert PDF to DOCX with Flow Recognition and Bullet Detection
//
// Demonstrates how to convert a local PDF file to a DOCX document using Aspose.Pdf's DocSaveOptions
// with flow recognition mode, bullet detection, and a custom horizontal proximity threshold.
//
// Aspose.PDF for .NET 26.11.0 example (Conversion), compile-tested before publishing.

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
                // Configure DOCX conversion options
                DocSaveOptions saveOptions = new DocSaveOptions
                {
                    // Output format: DOCX
                    Format = DocSaveOptions.DocFormat.DocX,
                    // Use flow recognition mode for layout analysis
                    Mode = DocSaveOptions.RecognitionMode.Flow,
                    // Enable bullet detection
                    RecognizeBullets = true,
                    // Adjust horizontal proximity threshold (float literal)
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
