// Extract Text from Link Annotations on Page 10
//
// Loads a PDF, finds all LinkAnnotation rectangles on page 10, extracts the text inside each
// rectangle using a TextFragmentAbsorber, and saves the combined result to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "extracted_links_page10.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least 10 pages (1‑based indexing)
                if (doc.Pages.Count < 10)
                {
                    Console.Error.WriteLine("The document has fewer than 10 pages.");
                    return;
                }

                // Get page 10 (Aspose.Pdf uses 1‑based page indexing)
                Page page = doc.Pages[10];

                // Filter annotations to only LinkAnnotation instances
                var linkAnnotations = page.Annotations.OfType<LinkAnnotation>();

                StringBuilder sb = new StringBuilder();

                foreach (LinkAnnotation link in linkAnnotations)
                {
                    // The rectangle defining the clickable area of the link
                    Aspose.Pdf.Rectangle linkRect = link.Rect;

                    // Use TextFragmentAbsorber and limit extraction to the link rectangle via TextSearchOptions
                    TextFragmentAbsorber absorber = new TextFragmentAbsorber();
                    absorber.TextSearchOptions = new TextSearchOptions(linkRect);
                    absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);

                    // Apply the absorber to the page
                    page.Accept(absorber);

                    // Append each extracted fragment (trimmed) to the result
                    foreach (TextFragment fragment in absorber.TextFragments)
                    {
                        sb.AppendLine(fragment.Text.Trim());
                    }
                }

                // Write all extracted link texts to a plain‑text file
                File.WriteAllText(outputPath, sb.ToString());
                Console.WriteLine($"Extracted text saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
