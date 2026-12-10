// Sanitize PDF by Removing Annotations
//
// Loads a PDF, clears all annotations on each page to sanitize the document, and saves the cleaned
// PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Privacy), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "sanitized_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Remove potentially unsafe content – clear all annotations on each page
            foreach (Page page in doc.Pages)
            {
                page.Annotations.Clear();
            }

            // NOTE: Aspose.Pdf's PdfSaveOptions no longer exposes ConvertPagesToImages or ImageDpi.
            // Rasterizing each page into an image is not directly supported via PdfSaveOptions.
            // If rasterization is required, a custom rendering loop must be used (e.g., render each page to a bitmap and embed it).
            // For the purpose of sanitisation we simply save the cleaned PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Sanitized PDF saved to '{outputPath}'.");
    }
}
