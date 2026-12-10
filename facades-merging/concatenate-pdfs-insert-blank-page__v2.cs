// Concatenate PDFs and Insert a Blank Page
//
// Demonstrates how to merge two PDF files using PdfFileEditor, then load the merged document,
// insert a blank page at its midpoint, and save the final PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF files to be concatenated
        const string pdf1Path = "first.pdf";
        const string pdf2Path = "second.pdf";

        // Path for the intermediate merged PDF
        const string mergedPath = "merged_temp.pdf";

        // Final output PDF with a blank page inserted in the middle
        const string outputPath = "final_output.pdf";

        // Verify input files exist
        if (!File.Exists(pdf1Path) || !File.Exists(pdf2Path))
        {
            Console.Error.WriteLine("One or both input PDF files are missing.");
            return;
        }

        // -------------------------------------------------
        // Step 1: Concatenate the two PDFs using PdfFileEditor
        // -------------------------------------------------
        // PdfFileEditor does NOT implement IDisposable – do NOT wrap it in a using block.
        PdfFileEditor editor = new PdfFileEditor();
        editor.Concatenate(pdf1Path, pdf2Path, mergedPath);

        // -------------------------------------------------
        // Step 2: Load the merged PDF, insert a blank page in the middle, and save
        // -------------------------------------------------
        using (Document doc = new Document(mergedPath))
        {
            // Aspose.Pdf uses 1‑based page indexing.
            // Calculate the position after which the blank page will be inserted.
            int middlePosition = (doc.Pages.Count / 2) + 1; // Insert after half of the pages

            // Insert a new blank page at the calculated position.
            // The overload without a Page argument creates an empty page automatically.
            doc.Pages.Insert(middlePosition);

            // Save the final PDF.
            doc.Save(outputPath);
        }

        // Optional: clean up the temporary merged file
        try
        {
            if (File.Exists(mergedPath))
                File.Delete(mergedPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Could not delete temporary file: {ex.Message}");
        }

        Console.WriteLine($"PDFs concatenated and blank page inserted. Output saved to '{outputPath}'.");
    }
}
