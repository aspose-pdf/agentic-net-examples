// Load PDF, define Rectangle covering page footer, enable LimitToPageBounds, extract footer text
// with TextAbsorber, and save to output.txt.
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
        const string inputPdf = "input.pdf";
        const string outputTxt = "output.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Assume we want to extract the footer from the first page
            Page page = doc.Pages[1]; // 1‑based indexing

            // Define a rectangle that covers the footer area (bottom 50 units of the page)
            double pageWidth = page.PageInfo.Width;
            double footerHeight = 50; // adjust as needed
            Aspose.Pdf.Rectangle footerRect = new Aspose.Pdf.Rectangle(0, 0, pageWidth, footerHeight);

            // Configure the TextAbsorber to limit extraction to the defined rectangle
            TextAbsorber absorber = new TextAbsorber();
            // Set extraction options – a formatting mode must be supplied in newer API versions
            absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);
            // Restrict the search to the footer rectangle
            absorber.TextSearchOptions = new TextSearchOptions(footerRect);

            // Apply the absorber to the page
            page.Accept(absorber);

            // Retrieve the extracted footer text
            string footerText = absorber.Text ?? string.Empty;

            // Save the extracted text to a plain‑text file
            File.WriteAllText(outputTxt, footerText);
        }

        Console.WriteLine($"Footer text extracted to '{outputTxt}'.");
    }
}
