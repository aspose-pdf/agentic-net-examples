// Convert PDF to DOCX with Flow Mode and Custom Proximity
//
// Demonstrates converting a local PDF file to DOCX using Aspose.Pdf's DocSaveOptions with flow
// recognition mode and a custom relative horizontal proximity setting.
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

        try
        {
            // Load the PDF document inside a using block for deterministic disposal.
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // Configure DocSaveOptions to produce a DOCX file with flow recognition mode
                // and a custom relative horizontal proximity.
                var saveOptions = new DocSaveOptions
                {
                    Format = DocSaveOptions.DocFormat.DocX,
                    Mode = DocSaveOptions.RecognitionMode.Flow,
                    RelativeHorizontalProximity = 0.3F
                };

                // Save the PDF as DOCX using the specified options.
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
