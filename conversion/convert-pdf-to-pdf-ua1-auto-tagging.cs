// Convert PDF to PDF/UA-1 with Automatic Tagging
//
// Demonstrates how to enable Aspose.Pdf automatic tagging, configure conversion options for
// PDF/UA‑1 compliance, convert the document, and save the result.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_ua.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Enable automatic tagging globally
        AutoTaggingSettings.Default.EnableAutoTagging = true;

        try
        {
            // Load the source PDF
            using (Document doc = new Document(inputPath))
            {
                // Configure conversion to PDF/UA-1 with auto‑tagging settings
                PdfFormatConversionOptions convOpts = new PdfFormatConversionOptions(PdfFormat.PDF_UA_1)
                {
                    AutoTaggingSettings = AutoTaggingSettings.Default
                };

                // Perform the conversion
                doc.Convert(convOpts);

                // Save the converted PDF/UA-1 document
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF/UA-1 saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}