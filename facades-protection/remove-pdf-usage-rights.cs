// Remove PDF Usage Rights with Aspose.Pdf
//
// Demonstrates how to load a PDF, detect embedded usage rights using PdfFileSignature, remove those
// rights if present, and save the cleaned document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // PdfFileSignature does not implement IDisposable, so a using block is not required
            PdfFileSignature signature = new PdfFileSignature();

            // Bind the loaded document to the signature handler
            signature.BindPdf(doc);

            // If the PDF contains usage rights, remove them
            if (signature.ContainsUsageRights())
            {
                signature.RemoveUsageRights();
            }

            // Save the cleaned document using Document.Save
            doc.Save(outputPath);
        }

        Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
    }
}
