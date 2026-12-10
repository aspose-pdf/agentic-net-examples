// Set PDF Creation Date Earlier Than Modification Date
//
// Shows how to load an existing PDF with Aspose.Pdf, set the CreationDate to a time before the
// ModDate, and save the updated file.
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
        const string outputPath = "CreationBeforeMod.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set dates: CreationDate earlier than ModDate
            DateTime now = DateTime.Now;
            doc.Info.CreationDate = now.AddDays(-1); // one day earlier
            doc.Info.ModDate = now;                  // current time

            // Save the modified document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with CreationDate earlier than ModDate: '{outputPath}'.");
    }
}