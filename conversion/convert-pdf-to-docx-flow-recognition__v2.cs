// Convert PDF to DOCX with Flow Recognition and Bullet Detection
//
// This example shows how to convert a local PDF file to a DOCX document using Aspose.Pdf's
// DocSaveOptions with flow recognition mode, bullet detection, and a custom horizontal proximity
// setting.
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

        // Configure DOCX save options as required
        DocSaveOptions docOptions = new DocSaveOptions
        {
            // Specify that the output format is DOCX
            Format = DocSaveOptions.DocFormat.DocX,
            // Use flow recognition mode for better layout handling
            Mode = DocSaveOptions.RecognitionMode.Flow,
            // Enable bullet list detection
            RecognizeBullets = true,
            // Adjust horizontal proximity threshold for element grouping (float literal)
            RelativeHorizontalProximity = 0.3f
        };

        // Load the PDF and save it as DOCX using the configured options
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            pdfDoc.Save(outputDocxPath, docOptions);
        }

        Console.WriteLine($"PDF successfully converted to DOCX: {outputDocxPath}");
    }
}