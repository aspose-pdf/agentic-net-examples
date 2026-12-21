// Convert PDF to PDF/X and Save to Stream
//
// Loads a PDF, converts it to PDF/X‑3 using PdfFormatConversionOptions, saves the converted
// document to a memory stream, and writes the stream to a file.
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
        const string outputPath = "output_pdfx.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source PDF
        using (Document srcDoc = new Document(inputPath))
        {
            // Configure conversion to PDF/X‑3
            PdfFormatConversionOptions convOptions = new PdfFormatConversionOptions(PdfFormat.PDF_X_3)
            {
                OptimizeFileSize = true
                // PuaSymbolsProcessingStrategy can be set here if needed
            };

            // Perform the conversion
            srcDoc.Convert(convOptions);

            // Save the converted PDF/X to a memory stream
            using (MemoryStream ms = new MemoryStream())
            {
                srcDoc.Save(ms);
                ms.Position = 0; // reset for reading

                // Persist the stream to a file
                File.WriteAllBytes(outputPath, ms.ToArray());
            }
        }

        Console.WriteLine($"PDF/X file saved to '{outputPath}'.");
    }
}