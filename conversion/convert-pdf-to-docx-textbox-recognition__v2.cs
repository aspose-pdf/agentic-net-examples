// Convert PDF to DOCX with Textbox Recognition
//
// Shows how to load a PDF and save it as a DOCX file using Aspose.Pdf's DocSaveOptions with DocX
// format, textbox recognition mode, and a custom relative horizontal proximity value.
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

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // Configure DocSaveOptions for DOCX output with the required settings
                DocSaveOptions docOptions = new DocSaveOptions
                {
                    // Specify DOCX format
                    Format = DocSaveOptions.DocFormat.DocX,
                    // Use Textbox recognition mode
                    Mode = DocSaveOptions.RecognitionMode.Textbox,
                    // Set the relative horizontal proximity parameter (float literal)
                    RelativeHorizontalProximity = 0.8f
                };

                // Save the PDF as DOCX using the explicit options (required for non‑PDF formats)
                pdfDoc.Save(outputDocxPath, docOptions);
            }

            Console.WriteLine($"Conversion completed: '{outputDocxPath}'");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}
