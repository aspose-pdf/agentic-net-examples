// Insert Pages from One PDF into Another Using Aspose.Pdf
//
// Shows how to copy a target PDF and insert pages 3‑5 from a source PDF at page 8 using
// Aspose.Pdf's Document and Pages.Insert methods.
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
        const string outputPath = "updated.pdf";

        // Verify input files exist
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

        // Copy the original target to the output location so we can modify it in‑place
        try
        {
            File.Copy(targetPath, outputPath, true);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to copy target file: {ex.Message}");
            return;
        }

        // Load the PDFs using the Document class (PdfFileEditor does not expose InsertPage)
        Document targetDoc = new Document(outputPath);
        Document sourceDoc = new Document(sourcePath);

        // Insert pages 3‑5 from source.pdf into output.pdf starting at page 8
        for (int srcPage = 3; srcPage <= 5; srcPage++)
        {
            int insertAt = 8 + (srcPage - 3); // positions 8, 9, 10
            try
            {
                // Pages collection is 1‑based. Insert expects the position where the new page will become.
                targetDoc.Pages.Insert(insertAt, sourceDoc.Pages[srcPage]);
                Console.WriteLine($"Inserted source page {srcPage} at position {insertAt}.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error inserting page {srcPage}: {ex.Message}");
                return;
            }
        }

        // Save the updated PDF
        targetDoc.Save(outputPath);
        Console.WriteLine($"Pages 3‑5 from '{sourcePath}' have been inserted into '{outputPath}' at page 8.");
    }
}
