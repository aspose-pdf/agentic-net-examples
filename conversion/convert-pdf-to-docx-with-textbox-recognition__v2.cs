// Convert PDF to DOCX with Textbox Recognition and Bullet Detection
//
// Demonstrates how to convert a local PDF file to DOCX using Aspose.Pdf with DocSaveOptions
// configured for textbox recognition, bullet detection, and custom horizontal proximity.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // All SaveOptions, including DocSaveOptions, are in this namespace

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

        // Configure DOCX conversion options
        DocSaveOptions docOptions = new DocSaveOptions
        {
            // Specify DOCX output format
            Format = DocSaveOptions.DocFormat.DocX,

            // Use textbox recognition mode
            Mode = DocSaveOptions.RecognitionMode.Textbox,

            // Enable bullet detection
            RecognizeBullets = true,

            // Adjust horizontal proximity for element grouping (float literal)
            RelativeHorizontalProximity = 0.3f
        };

        // Load the PDF and save as DOCX using the configured options
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            pdfDoc.Save(outputDocxPath, docOptions);
        }

        Console.WriteLine($"PDF successfully converted to DOCX: {outputDocxPath}");
    }
}
