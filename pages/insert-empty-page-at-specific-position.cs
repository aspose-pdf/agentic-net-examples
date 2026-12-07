using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF in a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Insert an empty page at 1‑based index 15
            // If the document has fewer than 14 pages, the new page will be added at the end.
            doc.Pages.Insert(15);

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Inserted page saved to '{outputPath}'.");
    }
}