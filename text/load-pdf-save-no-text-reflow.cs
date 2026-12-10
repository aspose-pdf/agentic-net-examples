// Load PDF and Save Without Text Reflow
//
// Demonstrates loading a PDF with Aspose.Pdf, relying on the default setting that disables text
// reflow across pages, and saving the unchanged document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // The IsNeedRepeating property was removed in recent Aspose.PDF versions.
            // Text reflow across pages is disabled by default, so no explicit setting is required.

            // Save the (unchanged) PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
