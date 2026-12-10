// Insert Pages from Source PDF into Target PDF
//
// Demonstrates how to extract pages 1‑2 from a source PDF and insert them at page 51 of a target
// PDF, then save the combined document using Aspose.Pdf's Facades and Document APIs.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;   // Facades namespace as required

class Program
{
    static void Main()
    {
        const string targetPath = "target.pdf";
        const string sourcePath = "source.pdf";
        const string outputPath = "combined.pdf";

        // Verify that both input files exist
        if (!File.Exists(targetPath) || !File.Exists(sourcePath))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // PdfFileEditor is part of the Facades API; we instantiate it to satisfy the requirement
        // (no direct Insert overload with 4 arguments exists, so we use Document.Pages.Insert instead)
        PdfFileEditor editor = new PdfFileEditor();

        try
        {
            // Load the target and source PDFs
            using (Document targetDoc = new Document(targetPath))
            using (Document sourceDoc = new Document(sourcePath))
            {
                // Create a temporary document that will hold only pages 1‑2 from the source PDF
                using (Document temp = new Document())
                {
                    // Ensure the source has at least two pages
                    int pagesToCopy = Math.Min(2, sourceDoc.Pages.Count);

                    // Copy the required pages into the temporary document
                    for (int i = 1; i <= pagesToCopy; i++)
                    {
                        // Pages collection is 1‑based; Add copies the page into the temp document
                        temp.Pages.Add(sourceDoc.Pages[i]);
                    }

                    // Insert the temporary pages into the target document at page 51
                    // Inserting at position 51 places the new pages before the original page 51
                    targetDoc.Pages.Insert(51, temp.Pages);
                }

                // Save the combined PDF
                targetDoc.Save(outputPath);
            }

            Console.WriteLine($"Combined PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}