// Remove Open Action from PDF
//
// Shows how to load a PDF with Aspose.Pdf, clear the document's OpenAction to eliminate any
// JavaScript or actions that run on opening, and save the modified file.
//
// Aspose.PDF for .NET 26.12.0 example (Actions), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Remove any open action (e.g., JavaScript that runs on document open)
            doc.OpenAction = null;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Open action removed and saved to '{outputPath}'.");
    }
}