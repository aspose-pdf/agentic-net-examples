// Remove Watermark Annotations from a Specific PDF Page
//
// Demonstrates how to load a PDF with Aspose.Pdf, locate all WatermarkAnnotation objects on page
// 17, delete them, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const int targetPageNumber = 17;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Verify the document has at least 17 pages (Aspose.Pdf uses 1‑based indexing)
                if (doc.Pages.Count < targetPageNumber)
                {
                    Console.Error.WriteLine($"Document contains only {doc.Pages.Count} pages; page {targetPageNumber} does not exist.");
                    return;
                }

                // Get page 17
                Page page = doc.Pages[targetPageNumber];

                // Collect all WatermarkAnnotation objects on the page
                List<WatermarkAnnotation> watermarks = new List<WatermarkAnnotation>();
                foreach (Annotation annot in page.Annotations)
                {
                    if (annot is WatermarkAnnotation wm)
                        watermarks.Add(wm);
                }

                // Remove each collected watermark annotation
                foreach (WatermarkAnnotation wm in watermarks)
                {
                    page.Annotations.Delete(wm);
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"All WatermarkAnnotation objects removed from page {targetPageNumber}. Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}