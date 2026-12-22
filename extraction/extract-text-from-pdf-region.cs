// Extract Text from a Specific PDF Region
//
// Demonstrates loading a PDF, defining a rectangular region, and extracting the text within that
// region using Aspose.Pdf's TextAbsorber and TextSearchOptions, then saving the result to a text
// file.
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

        // Define the region from which to extract text (llx, lly, urx, ury).
        // Adjust these coordinates as needed.
        Aspose.Pdf.Rectangle region = new Aspose.Pdf.Rectangle(100, 500, 400, 700);

        using (Document doc = new Document(inputPath))
        {
            // Set up a TextAbsorber with a search rectangle.
            TextAbsorber absorber = new TextAbsorber
            {
                TextSearchOptions = new TextSearchOptions(true) // "true" enables searching in annotations (required ctor argument)
                {
                    Rectangle = region
                }
            };

            // Extract text from the specified region.
            doc.Pages.Accept(absorber);
            string extractedText = absorber.Text;

            // Save the extracted text to a file.
            File.WriteAllText(outputPath, extractedText);
        }

        Console.WriteLine($"Extracted text saved to '{outputPath}'.");
    }
}
