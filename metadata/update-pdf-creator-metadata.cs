// Update PDF Creator Metadata
//
// Shows how to set the Creator field in a PDF's document information using Aspose.Pdf and save the
// modified file.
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
        const string outputPath = "CreatorUpdated.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Set the Creator metadata field
                doc.Info.Creator = "Acme Corp";

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Creator updated and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}