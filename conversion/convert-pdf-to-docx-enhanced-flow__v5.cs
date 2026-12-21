// Convert PDF to DOCX with Enhanced Flow Options
//
// Demonstrates loading a PDF with Aspose.Pdf, configuring DocSaveOptions for DOCX format using
// EnhancedFlow recognition mode and a custom horizontal proximity, then saving the document as a
// DOCX file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputDocxPath = "output.docx";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Configure DOCX save options as required
            DocSaveOptions docOptions = new DocSaveOptions
            {
                // Specify the output format as DOCX
                Format = DocSaveOptions.DocFormat.DocX,
                // Use the enhanced flow recognition mode
                Mode = DocSaveOptions.RecognitionMode.EnhancedFlow,
                // Adjust the horizontal proximity threshold (float literal)
                RelativeHorizontalProximity = 0.8f
            };

            // Save the PDF as DOCX using the configured options
            pdfDoc.Save(outputDocxPath, docOptions);
        }

        Console.WriteLine($"Conversion completed: '{outputDocxPath}'");
    }
}
