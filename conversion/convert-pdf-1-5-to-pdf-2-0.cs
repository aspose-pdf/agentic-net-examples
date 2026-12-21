// Convert PDF 1.5 to PDF 2.0 preserving metadata
//
// Demonstrates loading a PDF, converting it from version 1.5 to 2.0 using Aspose.Pdf while
// automatically retaining document metadata, and saving the result.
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
        const string outputPath = "ConvertedToPdf2.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF (PDF 1.5). Document.Info (metadata) is retained automatically.
        using (Document doc = new Document(inputPath))
        {
            // Convert the document to PDF 2.0. The Convert method requires a log stream.
            using (var logStream = new MemoryStream())
            {
                doc.Convert(logStream, PdfFormat.v_2_0, ConvertErrorAction.Delete);
            }

            // Save the converted PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Conversion completed. Saved as '{outputPath}'.");
    }
}
