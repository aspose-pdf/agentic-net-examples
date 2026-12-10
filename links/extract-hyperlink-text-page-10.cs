// Extract Hyperlink Texts from Page 10 of a PDF
//
// Loads a PDF, iterates over link annotations on page 10, extracts the visible text of each
// hyperlink, and saves the concatenated results to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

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
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "hyperlinks.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 10 pages (1‑based indexing)
            if (doc.Pages.Count < 10)
            {
                Console.Error.WriteLine("The document does not contain page 10.");
                return;
            }

            Page page = doc.Pages[10];
            StringBuilder sb = new StringBuilder();

            // Iterate over all annotations on page 10
            foreach (Annotation annot in page.Annotations)
            {
                // Process only link annotations (hyperlinks)
                if (annot is LinkAnnotation link)
                {
                    // Use TextFragmentAbsorber to extract the visible text within the link rectangle
                    TextFragmentAbsorber absorber = new TextFragmentAbsorber();
                    absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);
                    absorber.TextSearchOptions = new TextSearchOptions(link.Rect);

                    // Extract text from the specified rectangle
                    page.Accept(absorber);

                    foreach (TextFragment fragment in absorber.TextFragments)
                    {
                        string linkText = fragment.Text?.Trim();
                        if (!string.IsNullOrEmpty(linkText))
                        {
                            sb.AppendLine(linkText);
                        }
                    }
                }
            }

            // Write all collected hyperlink texts to a single text file
            File.WriteAllText(outputTxtPath, sb.ToString());
            Console.WriteLine($"Hyperlink texts from page 10 saved to '{outputTxtPath}'.");
        }
    }
}
