// Update PDF Subject Metadata
//
// Demonstrates how to set the Subject property of a PDF's metadata using Aspose.Pdf and save the
// updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "SubjectUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Update the Subject metadata
            doc.Info.Subject = "Financial Report";

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved with updated subject to '{outputPath}'.");
    }
}