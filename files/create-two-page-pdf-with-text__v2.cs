// Create Two-Page PDF with Text using Aspose.Pdf
//
// Demonstrates how to generate a PDF document, add two separate pages, insert distinct text on each
// page, and save the file using Aspose.Pdf for .NET.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "TwoPageText.pdf";

        // Ensure output directory exists (if any)
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document and add pages explicitly
        using (Document doc = new Document())
        {
            // First page
            Page firstPage = doc.Pages.Add();
            firstPage.Paragraphs.Add(new TextFragment("Page One Text"));

            // Second page
            Page secondPage = doc.Pages.Add();
            secondPage.Paragraphs.Add(new TextFragment("Page Two Text"));

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
