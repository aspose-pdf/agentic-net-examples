// Set PDF Creation and Modification Dates
//
// Demonstrates how to programmatically set the creation and modification timestamps of a PDF using
// Aspose.Pdf. The example loads an existing PDF, updates its metadata, and saves the result.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs ZUGFeRD operators), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_timestamped.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF, set creation and modification dates, then save
        using (Document doc = new Document(inputPath))
        {
            DateTime now = DateTime.Now;
            doc.Info.CreationDate = now;          // set creation timestamp
            doc.Info.ModDate = now;               // set modification timestamp (correct property name)

            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated timestamps to '{outputPath}'.");
    }
}
