// Delete Last Five Pages from PDF
//
// Shows how to remove the last five pages of a PDF document using Aspose.Pdf's PdfFileEditor.Delete
// method.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Determine total page count using Document (must be disposed)
        int totalPages;
        using (Document doc = new Document(inputPath))
        {
            totalPages = doc.Pages.Count;
        }

        if (totalPages < 5)
        {
            Console.Error.WriteLine("Document has fewer than 5 pages; nothing to delete.");
            return;
        }

        // Build array of the last five page numbers (1‑based indexing)
        int[] pagesToDelete = Enumerable.Range(totalPages - 4, 5).ToArray();

        // PdfFileEditor does NOT implement IDisposable; do NOT wrap in using
        PdfFileEditor editor = new PdfFileEditor();

        // Delete specified pages and save to outputPath
        // Correct signature: Delete(string inputFile, int[] pages, string outputFile)
        editor.Delete(inputPath, pagesToDelete, outputPath);

        Console.WriteLine($"Deleted pages {string.Join(", ", pagesToDelete)} from '{inputPath}'.");
        Console.WriteLine($"Result saved to '{outputPath}'.");
    }
}
