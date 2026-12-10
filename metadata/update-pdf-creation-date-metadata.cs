// Update PDF Creation Date Metadata
//
// Demonstrates how to modify the CreationDate property in a PDF's document information dictionary
// using Aspose.Pdf and save the updated file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";               // source PDF
        const string outputPath = "CreationDateUpdated.pdf"; // destination PDF

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Update the creation date metadata
            doc.Info.CreationDate = new DateTime(2023, 5, 1);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved with updated CreationDate to '{outputPath}'.");
    }
}