// Convert PDF to DOCX with Custom Metadata
//
// Shows how to convert a PDF to DOCX using Aspose.Pdf while setting custom metadata properties such
// as Author and Title.
//
// Aspose.PDF for .NET 26.11.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputDocxPath = "output.docx";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Set custom metadata properties
            pdfDoc.Info.Author = "John Doe";
            pdfDoc.Info.Title  = "Converted Document";

            // Prepare DOCX save options (required to output DOCX format)
            DocSaveOptions docxOptions = new DocSaveOptions
            {
                Format = DocSaveOptions.DocFormat.DocX
            };

            // Save the PDF as DOCX using the explicit save options
            pdfDoc.Save(outputDocxPath, docxOptions);
        }

        Console.WriteLine($"PDF successfully converted to DOCX: {outputDocxPath}");
    }
}