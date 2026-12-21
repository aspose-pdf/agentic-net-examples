// Convert PDF to XPS with Transparent Texts
//
// Shows how to load a PDF using Aspose.Pdf and save it as an XPS document while preserving
// transparent text objects.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Core PDF API and all SaveOptions subclasses

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.xps";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Configure XPS save options – enable saving of transparent text objects
            XpsSaveOptions xpsOptions = new XpsSaveOptions
            {
                SaveTransparentTexts = true
            };

            // Save as XPS; passing the options ensures the correct format is used
            doc.Save(outputPath, xpsOptions);
        }

        Console.WriteLine($"PDF successfully saved as XPS with transparent texts to '{outputPath}'.");
    }
}