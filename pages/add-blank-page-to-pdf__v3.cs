using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "AddedBlank.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the existing PDF; using ensures proper disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page at the end (pages are 1‑based)
            doc.Pages.Add();

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Blank page added and saved as '{outputPath}'.");
    }
}