// Convert PDF to Markdown with Embedded Images
//
// Demonstrates loading a PDF file and saving it as a Markdown document using Aspose.Pdf,
// configuring the save options to use HTML <img> tags and store images in a separate folder.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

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

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Configure Markdown save options: use <img> HTML tag and set images folder
                MarkdownSaveOptions mdOptions = new MarkdownSaveOptions
                {
                    UseImageHtmlTag        = true,
                    ResourcesDirectoryName = "md_images"
                };

                // Save as Markdown with the specified options
                doc.Save(outputPath, mdOptions);
            }

            Console.WriteLine($"Markdown file saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}