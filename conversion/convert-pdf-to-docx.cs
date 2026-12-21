// Convert PDF to DOCX with Aspose.Pdf
//
// Shows how to load a PDF file and save it as a DOCX document using Aspose.Pdf's DocSaveOptions.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Explicitly specify DOCX format via DocSaveOptions
            DocSaveOptions docOptions = new DocSaveOptions
            {
                Format = DocSaveOptions.DocFormat.DocX
            };

            // Save the PDF as a DOCX file
            pdfDoc.Save(outputPath, docOptions);
        }

        Console.WriteLine($"PDF successfully saved as DOCX to '{outputPath}'.");
    }
}