// Convert PDF to Markdown with Embedded Images
//
// Demonstrates loading a PDF file, configuring Markdown export options to use HTML <img> tags and
// store images in a subfolder, and saving the result as a Markdown document.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Core Aspose.Pdf namespace (contains Document and MarkdownSaveOptions)

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.md";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Error: File not found – {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Configure Markdown export options
            MarkdownSaveOptions mdOptions = new MarkdownSaveOptions
            {
                // Use <img> HTML tags for embedded images
                UseImageHtmlTag = true,
                // Store extracted images in a subfolder named "images"
                ResourcesDirectoryName = "images"
            };

            // Save the document as Markdown with the specified options
            doc.Save(outputPath, mdOptions);
        }

        Console.WriteLine($"PDF successfully converted to Markdown: {outputPath}");
    }
}