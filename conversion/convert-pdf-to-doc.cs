// Convert PDF to DOC with Aspose.Pdf
//
// Shows how to load a PDF file using Aspose.Pdf and save it as a Microsoft Word DOC by configuring
// DocSaveOptions.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Core PDF API and SaveOptions subclasses

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.doc";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document pdfDoc = new Document(inputPath))
        {
            // Configure DOC save options (required for non‑PDF output)
            DocSaveOptions docOpts = new DocSaveOptions
            {
                // Explicitly specify the DOC format (as opposed to DOCX)
                Format = DocSaveOptions.DocFormat.Doc
            };

            // Save as DOC using the options; without options the file would be saved as PDF
            pdfDoc.Save(outputPath, docOpts);
        }

        Console.WriteLine($"PDF successfully converted to DOC: {outputPath}");
    }
}