// Add Empty Page to PDF and Save via Stream
//
// Demonstrates loading an existing PDF with Aspose.Pdf, appending an empty page, and saving the
// result to a file stream.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;   // Core Aspose.Pdf namespace

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add an empty page at the end of the document
            doc.Pages.Add();

            // Save the modified PDF to a file stream (also wrapped in using)
            using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                doc.Save(outStream);
            }
        }

        Console.WriteLine($"PDF saved with an added empty page to '{outputPath}'.");
    }
}