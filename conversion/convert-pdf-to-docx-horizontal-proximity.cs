// Convert PDF to DOCX with Custom Horizontal Proximity
//
// Demonstrates converting a local PDF file to DOCX using Aspose.Pdf's DocSaveOptions, setting the
// output format to DOCX and adjusting the RelativeHorizontalProximity to 0.8.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // All SaveOptions subclasses are in this namespace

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Configure DOCX save options
            DocSaveOptions docOptions = new DocSaveOptions
            {
                // Specify the desired output format (DOCX)
                Format = DocSaveOptions.DocFormat.DocX,
                // Adjust the proximity threshold for horizontal text grouping (float literal)
                RelativeHorizontalProximity = 0.8f
            };

            // Save the PDF as DOCX using the explicit options
            pdfDoc.Save(outputDocxPath, docOptions);
        }

        Console.WriteLine($"Conversion completed: '{outputDocxPath}'");
    }
}
