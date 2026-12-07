using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "DeleteAddTwo.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing.
            // Delete pages 5 and 4 (delete higher index first to keep numbering correct)
            if (doc.Pages.Count >= 5)
                doc.Pages.Delete(5);
            if (doc.Pages.Count >= 4)
                doc.Pages.Delete(4);

            // Add two blank pages at the end of the document
            doc.Pages.Add();
            doc.Pages.Add();

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved as '{outputPath}'.");
    }
}