// Extract Header Text from PDF Using Rectangle Bounds
//
// Demonstrates how to load a PDF, define a rectangle covering the header area, limit text
// extraction to that region, and save the extracted header text to a file.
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
            // Define a rectangle that covers the header area (lower‑left X, lower‑left Y, upper‑right X, upper‑right Y).
            Aspose.Pdf.Rectangle headerRect = new Aspose.Pdf.Rectangle(0, 750, 595, 842);

            // Use TextFragmentAbsorber and restrict extraction to the rectangle via TextSearchOptions.
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            absorber.TextSearchOptions = new TextSearchOptions(headerRect);

            // Extract text from the first page (1‑based indexing).
            doc.Pages[1].Accept(absorber);

            // Save the extracted header text to a text file.
            File.WriteAllText(outputPath, absorber.Text);
        }

        Console.WriteLine($"Header text saved to '{outputPath}'.");
    }
}
