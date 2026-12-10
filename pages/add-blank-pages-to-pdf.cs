// Add Blank Pages to PDF
//
// Shows how to load an existing PDF, append three blank pages sequentially, and save the expanded
// document to a new file using Aspose.Pdf.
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
        const string outputPath = "expanded.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF; using ensures deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add three new blank pages at the end of the document
            doc.Pages.Add(); // first new page
            doc.Pages.Add(); // second new page
            doc.Pages.Add(); // third new page

            // Save the updated PDF to a new file
            doc.Save(outputPath);
        }

        Console.WriteLine($"Expanded PDF saved to '{outputPath}'.");
    }
}