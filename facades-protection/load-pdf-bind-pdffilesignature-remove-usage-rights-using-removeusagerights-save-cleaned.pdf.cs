// Load Pdf Bind Pdffilesignature Remove Usage Rights Using Removeusagerights Save Cleaned.Pdf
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
        const string inputPath = "input.pdf";
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileSignature is a Facade class (not IDisposable)
        PdfFileSignature pdfSignature = new PdfFileSignature();

        // Bind the PDF document to the signature object
        pdfSignature.BindPdf(inputPath);

        // Remove any usage rights present in the PDF
        pdfSignature.RemoveUsageRights();

        // Save the cleaned PDF
        pdfSignature.Save(outputPath);

        Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
    }
}