// Convert PDF to DOCX with Enhanced Flow and Bullet Recognition
//
// Shows how to load a PDF file and save it as a DOCX using Aspose.Pdf's DocSaveOptions with
// EnhancedFlow mode, bullet detection, and a custom horizontal proximity setting.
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

        // Verify the source PDF exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF and convert it to DOCX using DocSaveOptions
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Configure DocSaveOptions with the required settings
            DocSaveOptions docOptions = new DocSaveOptions
            {
                // Specify DOCX output format
                Format = DocSaveOptions.DocFormat.DocX,

                // Use the enhanced flow recognition mode
                Mode = DocSaveOptions.RecognitionMode.EnhancedFlow,

                // Enable bullet detection
                RecognizeBullets = true,

                // Adjust horizontal proximity for element grouping (float literal)
                RelativeHorizontalProximity = 0.3f
            };

            // Save the document as DOCX using the configured options
            pdfDoc.Save(outputDocxPath, docOptions);
        }

        Console.WriteLine($"PDF successfully converted to DOCX: {outputDocxPath}");
    }
}