// Remove All Annotations from a PDF
//
// Shows how to load a PDF with Aspose.Pdf, clear every annotation on each page, and save the
// cleaned document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_no_annotations.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document using the high‑level Aspose.Pdf API.
            Document pdf = new Document(inputPath);

            // Remove every annotation from each page.
            foreach (Page page in pdf.Pages)
            {
                page.Annotations.Clear();
            }

            // Save the cleaned document.
            pdf.Save(outputPath);
            Console.WriteLine($"All annotations removed. Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
