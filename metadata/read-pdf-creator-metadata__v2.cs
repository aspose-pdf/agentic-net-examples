// Read PDF Creator Metadata and Save to Text File
//
// The example loads a PDF file, extracts the Creator value from its Info dictionary, and writes the
// value to a plain text file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "Creator.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Read the Creator metadata from the document's Info dictionary
            string creator = doc.Info.Creator ?? string.Empty;

            // Write the Creator value to a text file
            File.WriteAllText(outputPath, creator);
        }

        Console.WriteLine($"Creator metadata written to '{outputPath}'.");
    }
}