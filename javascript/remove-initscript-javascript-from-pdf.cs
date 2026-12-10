// Remove InitScript JavaScript from PDF
//
// Loads a PDF using Aspose.Pdf, removes the JavaScript entry with key "InitScript", and saves the
// updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Javascript), compile-tested before publishing.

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
            // Remove the JavaScript entry with key "InitScript" (no effect if it does not exist)
            doc.JavaScript.Remove("InitScript");

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved without InitScript to '{outputPath}'.");
    }
}