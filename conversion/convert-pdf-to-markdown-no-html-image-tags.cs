// Convert PDF to Markdown without HTML Image Tags
//
// Shows how to load a PDF using Aspose.Pdf and save it as a Markdown file while disabling the
// generation of HTML <img> tags.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Core API and all SaveOptions subclasses are here

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.md";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Configure Markdown saving options – set UseImageHtmlTag to false
            MarkdownSaveOptions mdOptions = new MarkdownSaveOptions
            {
                UseImageHtmlTag = false
            };

            // Save as Markdown; passing the options ensures the correct format is used
            doc.Save(outputPath, mdOptions);
        }

        Console.WriteLine($"PDF successfully saved as Markdown to '{outputPath}'.");
    }
}