// Extract Scaled Text from Page 33 of a PDF
//
// Demonstrates loading a PDF, configuring TextAbsorber with a 2.0 scale factor for a specific page,
// extracting the widened column text, and saving it to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            if (doc.Pages.Count < 33)
            {
                Console.Error.WriteLine("Document has fewer than 33 pages.");
                return;
            }

            TextAbsorber absorber = new TextAbsorber();
            absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);
            absorber.ExtractionOptions.ScaleFactor = 2.0;

            doc.Pages[33].Accept(absorber);
            string extractedText = absorber.Text;

            File.WriteAllText(outputPath, extractedText);
        }

        Console.WriteLine($"Extracted text saved to '{outputPath}'.");
    }
}