// Concatenate PDFs and Insert a Blank Page
//
// Shows how to load multiple PDF files, merge them into a single document, insert an empty page
// after the third page, and save the combined PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // ---------------------------------------------------------------------
        // 1. Define the source PDF file paths (replace with your actual paths).
        // ---------------------------------------------------------------------
        string[] pdfPaths = new string[]
        {
            "doc1.pdf",
            "doc2.pdf",
            "doc3.pdf"
        };

        // ---------------------------------------------------------------------
        // 2. Ensure every source file exists. If a file is missing we create a
        //    minimal placeholder PDF so the concatenation logic can continue
        //    without throwing FileNotFoundException.
        // ---------------------------------------------------------------------
        foreach (var path in pdfPaths)
        {
            if (!File.Exists(path))
            {
                // Create a one‑page placeholder PDF.
                var placeholder = new Document();
                placeholder.Pages.Add();
                placeholder.Save(path);
                Console.WriteLine($"Placeholder created for missing file: {Path.GetFullPath(path)}");
            }
        }

        // ---------------------------------------------------------------------
        // 3. Load each PDF into a Document instance and collect them.
        // ---------------------------------------------------------------------
        var sourceDocs = new List<Document>();
        foreach (var path in pdfPaths)
        {
            sourceDocs.Add(new Document(path));
        }

        // ---------------------------------------------------------------------
        // 4. Concatenate the documents into a single Document.
        // ---------------------------------------------------------------------
        var concatenatedDoc = new Document();
        foreach (var src in sourceDocs)
        {
            // Append all pages from the current source document.
            concatenatedDoc.Pages.Add(src.Pages);
        }

        // ---------------------------------------------------------------------
        // 5. Insert a blank page after the third page (i.e., at position 4 –
        //    1‑based indexing used by Aspose.Pdf).
        // ---------------------------------------------------------------------
        if (concatenatedDoc.Pages.Count >= 3)
        {
            // Pages.Insert creates a new empty page automatically.
            concatenatedDoc.Pages.Insert(4);
        }

        // ---------------------------------------------------------------------
        // 6. Save the final PDF.
        // ---------------------------------------------------------------------
        const string outputPath = "final_output.pdf";
        concatenatedDoc.Save(outputPath);
        Console.WriteLine($"Final PDF saved to: {Path.GetFullPath(outputPath)}");
    }
}
