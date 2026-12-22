// Load PDF, define Rectangle covering logo area, enable LimitToPageBounds, extract logo-related
// text with TextAbsorber, and save to output.txt.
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
            // Access the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Define the rectangle that covers the logo area (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle logoRect = new Aspose.Pdf.Rectangle(50, 700, 200, 800);

            // Create a TextAbsorber to extract text
            TextAbsorber absorber = new TextAbsorber();

            // Configure extraction options: limit extraction to the rectangle and stay within page bounds
            absorber.TextSearchOptions = new TextSearchOptions(logoRect)
            {
                LimitToPageBounds = true
            };

            // Apply the absorber to the specific page
            page.Accept(absorber);

            // Retrieve the extracted text
            string extractedText = absorber.Text ?? string.Empty;

            // Write the extracted text to a plain‑text file
            File.WriteAllText(outputPath, extractedText);
        }

        Console.WriteLine($"Logo text extracted to '{outputPath}'.");
    }
}
