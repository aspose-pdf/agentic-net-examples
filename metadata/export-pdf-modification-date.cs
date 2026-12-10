// Export PDF Modification Date to Text File
//
// Loads a PDF using Aspose.Pdf, reads the ModDate from the document's Info dictionary, and writes
// the timestamp to a text file.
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
        const string outputPath = "ModDate.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for proper disposal
        using (Document doc = new Document(pdfPath))
        {
            // Read the modification date from the document's Info dictionary
            DateTime? modDate = doc.Info.ModDate;

            // Convert to ISO 8601 string; handle missing value
            string text = modDate?.ToString("o") ?? "ModDate not set";

            // Export the timestamp to a text file
            File.WriteAllText(outputPath, text);
        }

        Console.WriteLine($"ModDate exported to '{outputPath}'.");
    }
}