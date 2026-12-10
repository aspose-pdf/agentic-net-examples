// Delete Specific Pages and Append Blank Pages
//
// Demonstrates how to load a PDF, remove pages 8 and 9, add two blank pages at the end, and save
// the result using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "DeleteAddMultiple.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Delete pages 9 and 8.
            // Delete the higher page number first to keep indices correct.
            if (doc.Pages.Count >= 9)
                doc.Pages.Delete(9);
            if (doc.Pages.Count >= 8)
                doc.Pages.Delete(8);

            // Add two blank pages at the end of the document
            doc.Pages.Add(); // first blank page
            doc.Pages.Add(); // second blank page

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved as '{outputPath}'.");
    }
}