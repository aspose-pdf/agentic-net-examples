// Update PDF Keywords Metadata
//
// Shows how to load a PDF with Aspose.Pdf, change the Keywords metadata field, and save the
// modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "KeywordsUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document within a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Update the Keywords metadata
            doc.Info.Keywords = "finance, Q4, analysis";

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved with updated keywords to '{outputPath}'.");
    }
}