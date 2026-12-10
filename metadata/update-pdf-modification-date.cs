// Update PDF Modification Date Metadata
//
// Shows how to set the ModDate property in a PDF's document information dictionary using Aspose.Pdf
// and save the updated file.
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
        const string outputPath = "ModDateUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set the modification date in the document's metadata
            doc.Info.ModDate = new DateTime(2023, 6, 15);

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved updated PDF to '{outputPath}'.");
    }
}