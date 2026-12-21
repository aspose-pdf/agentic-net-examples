// Convert PDF/A-3b to Regular PDF
//
// Loads a PDF/A-3b document using Aspose.Pdf, removes the PDF/A compliance by saving it as a
// standard PDF, and writes the result to a new file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input_pdfa3b.pdf";
        const string outputPath = "output_regular.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF/A-3b document
            using (Document doc = new Document(inputPath))
            {
                // Save the document as a regular PDF (removes PDF/A compliance)
                doc.Save(outputPath, SaveFormat.Pdf);
            }

            Console.WriteLine($"Regular PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
