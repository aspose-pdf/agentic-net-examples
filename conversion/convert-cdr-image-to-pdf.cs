// Convert CDR Image to PDF
//
// Shows how to load a CorelDRAW (CDR) file using CdrLoadOptions and save it as a PDF with
// Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // Document, CdrLoadOptions, etc.

class Program
{
    static void Main()
    {
        const string inputPath  = "image.cdr";
        const string outputPath = "image.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the CDR image using CdrLoadOptions
            CdrLoadOptions loadOptions = new CdrLoadOptions();

            // Wrap Document in a using block for deterministic disposal
            using (Document doc = new Document(inputPath, loadOptions))
            {
                // Save the document as PDF (default format)
                doc.Save(outputPath);
            }

            Console.WriteLine($"Conversion successful: '{outputPath}'");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}