// Convert PDF to EPUB using Aspose.Pdf
//
// Shows how to open a PDF document with Aspose.Pdf and save it as an EPUB file using the default
// EpubSaveOptions.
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
        const string outputPath = "output.epub";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Open the PDF document inside a using block for deterministic disposal.
            using (Document doc = new Document(inputPath))
            {
                // Create default EPUB save options. Passing the options forces EPUB output.
                EpubSaveOptions epubOptions = new EpubSaveOptions();

                // Save the document as EPUB using the specified options.
                doc.Save(outputPath, epubOptions);
            }

            Console.WriteLine($"PDF successfully converted to EPUB: '{outputPath}'");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}