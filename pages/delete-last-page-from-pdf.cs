using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "TrimmedEnd.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Open the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least one page
                if (doc.Pages.Count == 0)
                {
                    Console.Error.WriteLine("Document contains no pages.");
                    return;
                }

                // Pages are 1‑based; delete the last page
                int lastPageIndex = doc.Pages.Count; // last page number
                doc.Pages.Delete(lastPageIndex);

                // Save the modified document as PDF (default format)
                doc.Save(outputPath);
            }

            Console.WriteLine($"Trimmed PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
        }
    }
}