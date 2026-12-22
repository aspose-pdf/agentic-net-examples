// Extract Highlighted Text from a Specific PDF Page
//
// Shows how to load a PDF, retrieve highlighted text from TextMarkupAnnotations on page 4 using
// GetMarkedTextFragments, and save the extracted text to a plain‑text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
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

        // Load PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 4 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("PDF has fewer than 4 pages.");
                return;
            }

            // Access page 4
            Page page = doc.Pages[4];

            // Accumulate highlighted text from all TextMarkupAnnotations on the page
            string highlightedText = string.Empty;

            foreach (Annotation annot in page.Annotations)
            {
                // Process only TextMarkupAnnotation (e.g., Highlight)
                if (annot is TextMarkupAnnotation textMarkup)
                {
                    // Retrieve the text fragments marked by this annotation
                    TextFragmentCollection fragments = textMarkup.GetMarkedTextFragments();

                    foreach (TextFragment fragment in fragments)
                    {
                        highlightedText += fragment.Text;
                    }
                }
            }

            // Save the extracted text to a plain‑text file
            File.WriteAllText(outputPath, highlightedText);
        }

        Console.WriteLine($"Extracted highlighted text saved to '{outputPath}'.");
    }
}