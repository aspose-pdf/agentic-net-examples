// Detect and Remove PDF Usage Rights
//
// Demonstrates how to bind a PDF with PdfFileSignature, check for extended usage rights, remove
// them if present, and save the resulting PDF without those rights.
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
        const string outputPath = "result.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create a PdfFileSignature object (facade for PDF signatures and usage rights)
        PdfFileSignature pdfSignature = new PdfFileSignature();

        // Bind the PDF file to the signature object
        pdfSignature.BindPdf(inputPath);

        // Detect whether the PDF contains extended usage rights
        bool hasUsageRights = pdfSignature.ContainsUsageRights();
        Console.WriteLine($"Contains usage rights: {hasUsageRights}");

        // Remove usage rights if they exist
        if (hasUsageRights)
        {
            pdfSignature.RemoveUsageRights();
        }

        // Save the resulting PDF without usage rights
        pdfSignature.Save(outputPath);
        Console.WriteLine($"Saved PDF without usage rights to '{outputPath}'.");
    }
}