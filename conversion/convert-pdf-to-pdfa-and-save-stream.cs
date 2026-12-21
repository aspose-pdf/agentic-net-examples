// Convert PDF to PDF/A and Save to Stream
//
// Shows how to load a PDF with Aspose.Pdf, convert it to PDF/A‑1B using PdfFormatConversionOptions,
// and write the resulting PDF/A from a MemoryStream to a file.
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
        const string outputPath = "output_pdfa.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the source PDF
            using (Document doc = new Document(inputPath))
            {
                // Configure PDF/A conversion options (PDF/A-1B)
                PdfFormatConversionOptions conversionOpts = new PdfFormatConversionOptions(PdfFormat.PDF_A_1B)
                {
                    OptimizeFileSize = true
                    // PuaSymbolsProcessingStrategy is optional; defaults are safe
                };

                // Convert the document to PDF/A
                doc.Convert(conversionOpts);

                // Save the PDF/A document to a memory stream
                using (MemoryStream ms = new MemoryStream())
                {
                    doc.Save(ms);
                    ms.Position = 0; // reset stream position before writing

                    // Persist the stream content to a local file
                    File.WriteAllBytes(outputPath, ms.ToArray());
                }
            }

            Console.WriteLine($"PDF/A file saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}