// Create PDF with Different Page Backgrounds
//
// Demonstrates how to create a PDF, add two pages, set a distinct background color for each page,
// and save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Output file path (adjust as needed)
        const string outputPath = "output.pdf";

        // Ensure the output directory exists (handle possible null from GetDirectoryName)
        string outDir = Path.GetDirectoryName(Path.GetFullPath(outputPath));
        if (!string.IsNullOrEmpty(outDir) && !Directory.Exists(outDir))
            Directory.CreateDirectory(outDir);

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // First page – set background via Page.Background
            Page page1 = doc.Pages.Add();
            page1.Background = Color.LightGray; // Aspose.Pdf.Color

            // Second page – different background
            Page page2 = doc.Pages.Add();
            page2.Background = Color.LightBlue; // Aspose.Pdf.Color

            // Save the PDF (default format is PDF)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
