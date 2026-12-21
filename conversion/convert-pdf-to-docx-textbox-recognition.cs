// Convert PDF to DOCX with Textbox Recognition
//
// Demonstrates loading a PDF, configuring DocSaveOptions for textbox recognition and horizontal
// proximity, and saving the document as a DOCX file using Aspose.Pdf.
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
            using (Document pdfDoc = new Document(inputPath))
            {
                // Configure DOCX save options as required
                var saveOptions = new DocSaveOptions();
                // Set the recognition mode (Textbox)
                saveOptions.Mode = DocSaveOptions.RecognitionMode.Textbox;
                // Set horizontal proximity threshold (float literal)
                saveOptions.RelativeHorizontalProximity = 0.3F;

                // Save the PDF as DOCX using the specified options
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
