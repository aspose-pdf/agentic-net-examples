// Convert PDF to DOCX with Enhanced Flow Recognition
//
// Shows how to load a PDF and save it as a DOCX file using Aspose.Pdf's DocSaveOptions with the
// DocX format and EnhancedFlow recognition mode.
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
                // Configure DOCX save options with the required format and recognition mode
                var saveOptions = new DocSaveOptions();
                saveOptions.Format = DocSaveOptions.DocFormat.DocX;               // set output format
                saveOptions.Mode = DocSaveOptions.RecognitionMode.EnhancedFlow;   // set recognition mode

                // Save the PDF as DOCX using the configured options
                pdfDoc.Save(outputPath, saveOptions);
            }

            Console.WriteLine($"PDF successfully converted to DOCX: '{outputPath}'");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}
