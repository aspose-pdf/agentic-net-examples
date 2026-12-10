// Add Empty Page to PDF and Save by File Path
//
// Loads an existing PDF, appends an empty page at the end, and saves the modified document using
// the Document.Save overload that accepts a file path.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add an empty page at the end of the document
            doc.Pages.Add();

            // Save the modified PDF using the overload that accepts only a file path
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}