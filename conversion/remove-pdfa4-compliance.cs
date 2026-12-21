// Convert PDF/A‑4 to Regular PDF
//
// Loads a PDF/A‑4 document, strips its PDF/A compliance by saving it as a standard PDF, and writes
// the result to a new file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input_pdfa4.pdf";
        const string outputPath = "output_regular.pdf";
        const string logPath = "conversion_log.xml"; // retained for possible future use

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF/A‑4 document
            using (Document doc = new Document(inputPath))
            {
                // Aspose.Pdf core API does not expose a PdfFormat.PDF enum value.
                // To strip PDF/A conformance, simply save the document as a regular PDF
                // using the SaveFormat enum. This produces a standard PDF without the
                // PDF/A tags.
                doc.Save(outputPath, SaveFormat.Pdf);
            }

            Console.WriteLine($"Converted PDF/A‑4 to regular PDF: '{outputPath}'");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
