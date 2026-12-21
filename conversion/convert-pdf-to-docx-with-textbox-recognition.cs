// Convert PDF to DOCX with Textbox Recognition and Bullet Detection
//
// Demonstrates converting a local PDF file to a DOCX document using Aspose.Pdf's DocSaveOptions
// with textbox recognition mode and bullet list detection enabled.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputDocxPath = "output.docx";

        // Verify the source PDF exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Configure DOCX save options as required
            DocSaveOptions docOptions = new DocSaveOptions
            {
                // Output format: DOCX
                Format = DocSaveOptions.DocFormat.DocX,
                // Use textbox recognition mode
                Mode = DocSaveOptions.RecognitionMode.Textbox,
                // Enable bullet list detection
                RecognizeBullets = true
            };

            // Save the PDF as DOCX using the configured options
            pdfDoc.Save(outputDocxPath, docOptions);
        }

        Console.WriteLine($"PDF successfully converted to DOCX: {outputDocxPath}");
    }
}