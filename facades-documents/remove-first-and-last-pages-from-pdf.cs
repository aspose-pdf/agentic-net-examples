// Remove First and Last Pages from PDF
//
// Shows how to delete the first and last pages of a PDF by obtaining the page count with
// Aspose.Pdf.Document and calling PdfFileEditor.Delete with an integer array.
//
// Aspose.PDF for .NET 26.11.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;                 // Core API for reading page count
using Aspose.Pdf.Facades;        // Facade API for page deletion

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

        try
        {
            // Determine the last page number using the core Document API
            int lastPage;
            using (Aspose.Pdf.Document doc = new Aspose.Pdf.Document(inputPath))
            {
                lastPage = doc.Pages.Count;   // 1‑based indexing
            }

            // Prepare an integer array with the first and last page numbers
            int[] pagesToDelete = new int[] { 1, lastPage };

            // Use the Facade PdfFileEditor to delete the specified pages
            PdfFileEditor editor = new PdfFileEditor();
            editor.Delete(inputPath, pagesToDelete, outputPath);

            Console.WriteLine($"First and last pages removed. Result saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}