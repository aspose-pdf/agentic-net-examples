// Convert PDF to EPUB with Automatic Content Recognition
//
// Demonstrates loading a PDF using Aspose.Pdf, configuring EpubSaveOptions for automatic content
// recognition, and saving the document as an EPUB file.
//
// Aspose.PDF for .NET 26.11.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.epub";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document; using ensures proper disposal
        using (Document doc = new Document(inputPath))
        {
            // Set EPUB save options with automatic content recognition
            EpubSaveOptions epubOptions = new EpubSaveOptions
            {
                ContentRecognitionMode = EpubSaveOptions.RecognitionMode.Flow
            };

            // Save the document as EPUB using the specified options
            doc.Save(outputPath, epubOptions);
        }

        Console.WriteLine($"PDF successfully converted to EPUB: {outputPath}");
    }
}