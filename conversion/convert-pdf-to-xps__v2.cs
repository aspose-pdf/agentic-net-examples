// Convert PDF to XPS with Aspose.Pdf
//
// Demonstrates loading a PDF file and saving it as an XPS document using Aspose.Pdf's default
// XpsSaveOptions.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Aspose.Pdf namespace contains Document and XpsSaveOptions

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.xps";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Save as XPS using the default XpsSaveOptions.
            // Passing the options is required; otherwise the file would be saved as PDF.
            doc.Save(outputPath, new XpsSaveOptions());
        }

        Console.WriteLine($"PDF successfully saved as XPS to '{outputPath}'.");
    }
}