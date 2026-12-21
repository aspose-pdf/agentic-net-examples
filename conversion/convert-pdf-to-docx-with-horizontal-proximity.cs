// Convert PDF to DOCX using DocSaveOptions
//
// Shows how to load a PDF with Aspose.Pdf, configure DocSaveOptions to specify DOCX format and
// adjust horizontal proximity, and save the document as a DOCX file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;   // All SaveOptions classes are in this namespace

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

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // Configure DocSaveOptions for DOCX output
                DocSaveOptions saveOptions = new DocSaveOptions
                {
                    // Specify the target format as DOCX
                    Format = DocSaveOptions.DocFormat.DocX,
                    // Adjust the proximity threshold for horizontal text grouping
                    RelativeHorizontalProximity = 0.3f // float literal required
                };

                // Save the PDF as DOCX using the explicit options (required for non‑PDF formats)
                pdfDoc.Save(outputDocxPath, saveOptions);
            }

            Console.WriteLine($"Conversion completed: '{outputDocxPath}'");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}
