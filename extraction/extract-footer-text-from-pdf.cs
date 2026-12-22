// Load PDF, set TextSearchOptions.Rectangle to footer area, enable LimitToPageBounds, extract
// footer text with TextAbsorber, and save to output.txt.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Assume all pages have the same size; obtain dimensions from the first page.
            Page firstPage = doc.Pages[1];
            double pageWidth  = firstPage.PageInfo.Width;
            double footerHeight = 50; // Height of the footer region.

            // Define the rectangle covering the footer area (bottom of the page).
            Aspose.Pdf.Rectangle footerRect = new Aspose.Pdf.Rectangle(
                llx: 0,
                lly: 0,
                urx: pageWidth,
                ury: footerHeight);

            // Configure TextAbsorber to search only within the footer rectangle
            // and to limit the search to page bounds.
            TextAbsorber absorber = new TextAbsorber();
            absorber.TextSearchOptions = new TextSearchOptions(true) // true => enable searching in annotations (required ctor argument)
            {
                Rectangle = footerRect,
                LimitToPageBounds = true
            };

            // Extract text from all pages using the configured absorber.
            doc.Pages.Accept(absorber);

            // Save the extracted footer text to a plain text file.
            File.WriteAllText(outputPath, absorber.Text);
        }

        Console.WriteLine($"Footer text extracted to '{outputPath}'.");
    }
}
