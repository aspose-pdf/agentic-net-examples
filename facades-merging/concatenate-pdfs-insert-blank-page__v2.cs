// Merge PDFs and Insert a Blank Page
//
// Demonstrates how to concatenate two PDF files using PdfFileEditor, then load the merged document,
// insert a blank page at its midpoint, and save the final PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath1   = "first.pdf";
        const string pdfPath2   = "second.pdf";
        const string mergedPath = "merged_temp.pdf";
        const string finalPath  = "final_output.pdf";

        // Verify source files exist
        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2))
        {
            Console.Error.WriteLine("One or both source PDF files are missing.");
            return;
        }

        // Concatenate the two PDFs using PdfFileEditor (no using – not IDisposable)
        PdfFileEditor editor = new PdfFileEditor();
        editor.Concatenate(pdfPath1, pdfPath2, mergedPath);

        // Load the concatenated document, insert a blank page in the middle, and save
        using (Document doc = new Document(mergedPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            int middleIndex = (doc.Pages.Count / 2) + 1; // position after the first half
            // Insert a new blank page at the calculated position (Pages.Insert creates a blank page)
            doc.Pages.Insert(middleIndex);

            // Save the final PDF
            doc.Save(finalPath);
        }

        // Optional: clean up the temporary merged file
        try { File.Delete(mergedPath); } catch { /* ignore cleanup errors */ }

        Console.WriteLine($"PDFs concatenated and blank page inserted. Output saved to '{finalPath}'.");
    }
}
