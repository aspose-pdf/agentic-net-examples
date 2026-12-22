// Extract Top Margin Text from PDF
//
// Demonstrates loading a PDF, defining a rectangle that covers the top margin, and using a
// TextFragmentAbsorber with search options to extract only the margin text, then saving it to a
// text file.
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
            // Use 1‑based indexing to get the first page
            Page page = doc.Pages[1];

            // Define a rectangle that covers the top margin (e.g., 50 units high)
            // Rectangle constructor: (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle marginRect = new Aspose.Pdf.Rectangle(
                llx: 0,
                lly: page.PageInfo.Height - 50,
                urx: page.PageInfo.Width,
                ury: page.PageInfo.Height);

            // Use TextFragmentAbsorber to limit extraction to the defined rectangle
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            // Restrict the search area to the margin rectangle
            absorber.TextSearchOptions = new TextSearchOptions(marginRect);
            // Keep pure text formatting (no extra spaces, line breaks, etc.)
            absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);

            // Extract text from the specified margin area of the page
            page.Accept(absorber);
            string marginText = absorber.Text ?? string.Empty;

            // Save the extracted text to a plain‑text file
            File.WriteAllText(outputPath, marginText);
        }

        Console.WriteLine($"Margin text extracted to '{outputPath}'.");
    }
}
