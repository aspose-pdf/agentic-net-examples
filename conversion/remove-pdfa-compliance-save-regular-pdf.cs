// Remove PDF/A Compliance and Save as Regular PDF
//
// Demonstrates loading a PDF/A‑1b document with Aspose.Pdf, removing its PDF/A compliance by saving
// it as a standard PDF, and handling basic file existence checks.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input_pdfa.pdf";
        const string outputPath = "output.pdf";
        const string logPath = "conversion_log.xml"; // retained for possible future use

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF/A‑1b document.
            using (Document doc = new Document(inputPath))
            {
                // Saving the document as a regular PDF removes PDF/A compliance.
                // Use SaveFormat.Pdf (core API) instead of the non‑existent PdfFormat.PDF.
                doc.Save(outputPath, SaveFormat.Pdf);
            }

            Console.WriteLine($"PDF/A compliance removed. Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
