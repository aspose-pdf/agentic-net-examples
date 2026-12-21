// Convert PDF to EPUB with Automatic Content Recognition
//
// Shows how to open a PDF using Aspose.Pdf and save it as an EPUB with ContentRecognitionMode set
// to Flow for automatic layout detection.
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
            // Open the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Configure EPUB save options with automatic content recognition
                EpubSaveOptions epubOptions = new EpubSaveOptions
                {
                    // Use the nested enum; Flow mode provides automatic layout detection
                    ContentRecognitionMode = EpubSaveOptions.RecognitionMode.Flow
                };

                // Save the document as EPUB using the specified options
                doc.Save(outputPath, epubOptions);
            }

            Console.WriteLine($"EPUB saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}