// Convert PDF to DOCX with Flow Layout and Bullet Recognition
//
// Demonstrates how to load a PDF file and save it as a DOCX document using Aspose.Pdf with
// flow‑based layout recognition and automatic bullet list detection.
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
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPath))
            {
                // Set up DOCX save options as required
                var saveOptions = new DocSaveOptions();
                // Specify the output format as DOCX
                saveOptions.Format = DocSaveOptions.DocFormat.DocX;
                // Use flow recognition mode for layout
                saveOptions.Mode = DocSaveOptions.RecognitionMode.Flow;
                // Enable bullet list detection
                saveOptions.RecognizeBullets = true;

                // Save the PDF as a DOCX file using the configured options
                pdfDoc.Save(outputPath, saveOptions);
            }

            Console.WriteLine($"PDF successfully converted to DOCX: '{outputPath}'");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Conversion failed: {ex.Message}");
        }
    }
}
