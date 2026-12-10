// Insert Pages from Source PDF into Target PDF
//
// Demonstrates loading two PDF documents, extracting pages 4‑9 from a source file, inserting them
// at page 115 of a target file, and saving the result using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string resultPath = "result.pdf";

        // Ensure the input files exist
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }
        if (!File.Exists(targetPath))
        {
            Console.Error.WriteLine($"Target file not found: {targetPath}");
            return;
        }

        try
        {
            // Load the PDFs using the Document class (the recommended way for page manipulation).
            Document targetDoc = new Document(targetPath);
            Document sourceDoc = new Document(sourcePath);

            // Insert pages 4‑9 from source.pdf into target.pdf at page 115.
            // Aspose.Pdf uses 1‑based page indexes.
            int insertAt = 115; // position where the first page will be inserted
            for (int srcPage = 4; srcPage <= 9; srcPage++)
            {
                // Clone the source page and insert it.
                Page pageToInsert = sourceDoc.Pages[srcPage];
                targetDoc.Pages.Insert(insertAt, pageToInsert);
                insertAt++; // subsequent pages should be inserted after the previously inserted one
            }

            // Save the modified document as the result file.
            targetDoc.Save(resultPath);

            Console.WriteLine($"Inserted pages 4‑9 from '{sourcePath}' into '{resultPath}' at position 115.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
