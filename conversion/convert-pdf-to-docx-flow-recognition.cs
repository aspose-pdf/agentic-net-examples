// Convert PDF to DOCX Using Flow Recognition
//
// Demonstrates loading a PDF with Aspose.Pdf, configuring DocSaveOptions for flow‑based text
// recognition, and saving the document as a DOCX file.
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

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Configure DOCX save options as required
                var saveOptions = new DocSaveOptions();
                // Set the recognition mode (Flow) via the correct property
                saveOptions.Mode = DocSaveOptions.RecognitionMode.Flow;
                // Set proximity threshold – literal must be a float
                saveOptions.RelativeHorizontalProximity = 0.8F;

                // Save the PDF as DOCX; format is inferred from the .docx extension
                doc.Save(outputPath, saveOptions);
            }

            Console.WriteLine($"PDF successfully converted to DOCX: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}
