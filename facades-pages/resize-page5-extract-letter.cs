// Resize Page 5 to Letter Size and Extract It
//
// Loads a PDF, changes page 5 to Letter dimensions, then uses PdfPageEditor to keep only that page
// and saves the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF with Document to modify page size.
        Document doc = new Document(inputPath);
        if (doc.Pages.Count < 5)
        {
            Console.Error.WriteLine("The source PDF does not contain a page 5.");
            return;
        }

        // Letter size = 8.5" x 11" = 612 x 792 points.
        Page page5 = doc.Pages[5];
        page5.SetPageSize(612, 792);

        // Save the intermediate PDF (with the new page size) to a temporary file.
        string tempPath = Path.GetTempFileName();
        doc.Save(tempPath);

        // Use PdfPageEditor to keep only page 5.
        PdfPageEditor editor = new PdfPageEditor();
        editor.BindPdf(tempPath);
        editor.ProcessPages = new int[] { 5 }; // 1‑based page numbers
        editor.Save(outputPath);
        // No Dispose/Close required for PdfPageEditor.

        // Clean up the temporary file.
        File.Delete(tempPath);

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
