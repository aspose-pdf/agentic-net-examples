// Convert PDF to DOCX with Textbox Recognition
//
// Shows how to load a PDF file and save it as a DOCX document using Aspose.Pdf's DocSaveOptions
// with the Textbox recognition mode.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // Core Aspose.Pdf namespace

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.docx";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        // Load the PDF and convert it to DOCX using DocSaveOptions
        using (Document pdfDoc = new Document(inputPath))
        {
            // Configure the save options for DOCX output with textbox recognition mode
            var docOptions = new DocSaveOptions();
            // The format is implied by the DocSaveOptions class, but can be set explicitly if the API version supports it
            docOptions.Format = DocSaveOptions.DocFormat.DocX;
            // Set the recognition mode via the correct property name "Mode"
            docOptions.Mode = DocSaveOptions.RecognitionMode.Textbox;

            // Save the document as DOCX; passing the options ensures non‑PDF output
            pdfDoc.Save(outputPath, docOptions);
        }

        Console.WriteLine($"PDF successfully converted to DOCX: {outputPath}");
    }
}
