// Extract PDF Header Text Using Rectangle Bounds
//
// Demonstrates loading a PDF, defining a rectangle that covers the header area, limiting text
// extraction to that region with TextFragmentAbsorber, and saving the extracted header text to a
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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Define a rectangle that covers the header area on the first page.
            // Coordinates: lower‑left x, lower‑left y, upper‑right x, upper‑right y.
            // Example: top 100 points of the page.
            Aspose.Pdf.Rectangle headerRect = new Aspose.Pdf.Rectangle(
                0,
                doc.Pages[1].PageInfo.Height - 100,
                doc.Pages[1].PageInfo.Width,
                doc.Pages[1].PageInfo.Height);

            // Use TextFragmentAbsorber and limit extraction to the defined rectangle via TextSearchOptions.
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            absorber.TextSearchOptions = new TextSearchOptions(headerRect);

            // Extract text from the first page only.
            doc.Pages[1].Accept(absorber);

            // Combine the extracted fragments into a single string.
            string extractedText = string.Empty;
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                extractedText += fragment.Text;
            }

            // Write the extracted header text to a text file.
            File.WriteAllText(outputPath, extractedText);
        }

        Console.WriteLine($"Header text extracted to '{outputPath}'.");
    }
}
