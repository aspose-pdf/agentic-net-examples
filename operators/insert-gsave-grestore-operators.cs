// Insert GSave and GRestore Operators on PDF Pages
//
// Demonstrates wrapping each page's content stream with GSave and GRestore operators using
// Aspose.Pdf and then saving the updated PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Operators), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators;   // GSave, GRestore operators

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

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Insert a GSave operator at the beginning of the content stream
                page.Contents.Insert(0, new GSave());

                // Append a GRestore operator at the end of the content stream
                page.Contents.Add(new GRestore());
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with GSave/GRestore operators to '{outputPath}'.");
    }
}