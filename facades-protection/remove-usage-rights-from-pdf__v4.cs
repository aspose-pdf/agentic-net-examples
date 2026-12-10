// Remove Usage Rights from PDF and Save Cleaned Document
//
// Demonstrates how to bind a PDF with PdfFileSignature, detect and remove any usage rights, and
// then save the cleaned PDF using the core Document API.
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
        const string tempPath   = "temp_cleaned.pdf";
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to the PdfFileSignature facade
        PdfFileSignature pdfSignature = new PdfFileSignature();
        pdfSignature.BindPdf(inputPath);

        // Detect usage rights (if any)
        bool hasUsageRights;
        try
        {
            // ContainsUsageRights throws NullReferenceException when the PDF has no usage‑rights dictionary
            hasUsageRights = pdfSignature.ContainsUsageRights();
        }
        catch (NullReferenceException)
        {
            hasUsageRights = false;
        }

        if (hasUsageRights)
        {
            Console.WriteLine("Usage rights detected. Removing them...");
        }
        else
        {
            Console.WriteLine("No usage rights present.");
        }

        // Remove usage rights from the document
        pdfSignature.RemoveUsageRights();

        // Save the modified PDF to a temporary file
        pdfSignature.Save(tempPath);
        pdfSignature.Close();

        // Load the temporary PDF with the core Document API and save the final cleaned file
        using (Document doc = new Document(tempPath))
        {
            doc.Save(outputPath);
        }

        // Clean up the temporary file
        try { File.Delete(tempPath); } catch { /* ignore cleanup errors */ }

        Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
    }
}
