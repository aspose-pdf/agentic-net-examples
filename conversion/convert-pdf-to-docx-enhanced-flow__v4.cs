// Convert PDF to DOCX with Enhanced Flow Recognition
//
// Demonstrates how to load a PDF with Aspose.Pdf, configure DocSaveOptions for DOCX output using
// EnhancedFlow recognition mode and a custom horizontal proximity, and save the result as a DOCX
// file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // DocSaveOptions resides in the Aspose.Pdf namespace

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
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
            // Configure DocSaveOptions for DOCX output with the required settings
            DocSaveOptions docOptions = new DocSaveOptions
            {
                // Specify the target format as DOCX
                Format = DocSaveOptions.DocFormat.DocX,
                // Use the enhanced flow recognition mode
                Mode = DocSaveOptions.RecognitionMode.EnhancedFlow,
                // Set the relative horizontal proximity threshold (float literal)
                RelativeHorizontalProximity = 0.3f
            };

            // Save the PDF as a DOCX file using the configured options
            pdfDoc.Save(outputDocxPath, docOptions);
        }

        Console.WriteLine($"Conversion completed: '{outputDocxPath}'");
    }
}
