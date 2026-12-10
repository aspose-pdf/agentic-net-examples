// Insert Blank Page at Beginning of PDF
//
// Shows how to insert a new blank page at the first position of an existing PDF document and save
// the modified file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Insert a new blank page at one‑based position 1 (first page)
            doc.Pages.Insert(1);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Blank page inserted and saved to '{outputPath}'.");
    }
}