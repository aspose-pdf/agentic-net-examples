// Convert PDF to Markdown with Aspose.Pdf
//
// Demonstrates opening a PDF file and saving it as a Markdown document using Aspose.Pdf's default
// MarkdownSaveOptions.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // All SaveOptions subclasses, including MarkdownSaveOptions, are in this namespace

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.md";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create default MarkdownSaveOptions (no custom settings required)
            MarkdownSaveOptions mdOptions = new MarkdownSaveOptions();

            // Save the document as Markdown using the options
            doc.Save(outputPath, mdOptions);
        }

        Console.WriteLine($"PDF successfully saved as Markdown to '{outputPath}'.");
    }
}