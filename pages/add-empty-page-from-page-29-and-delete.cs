// Add Empty Page Using MediaBox from Page 29 and Delete Original
//
// Loads a PDF, copies the MediaBox from page 29 to a new blank page appended at the end, removes
// the original page 29, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // not strictly needed but common for PDF ops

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 29 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 29)
            {
                Console.Error.WriteLine("Document does not contain page 29.");
                return;
            }

            // Capture the MediaBox rectangle from page 29
            Aspose.Pdf.Rectangle sourceMediaBox = doc.Pages[29].MediaBox;

            // Add an empty page at the end of the document
            Page newPage = doc.Pages.Add();

            // Assign the captured MediaBox to the new page
            newPage.MediaBox = sourceMediaBox;

            // Delete the original page 29
            doc.Pages.Delete(29);

            // Save the modified PDF (Document.Save without options writes PDF)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF processed and saved to '{outputPath}'.");
    }
}