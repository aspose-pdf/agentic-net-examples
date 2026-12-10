// Extract Invisible Text from PDF
//
// Demonstrates how to add an invisible TextFragment to a PDF, save the document, and then extract
// only those hidden text fragments to a plain‑text file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output_with_hidden.pdf";
        const string outputTxtPath = "extracted_hidden_text.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Add an invisible TextFragment to the first page
            // Page indexing is 1‑based in Aspose.Pdf
            Page page = doc.Pages[1];

            // Create the hidden text fragment
            TextFragment hiddenFragment = new TextFragment("This is hidden text");
            // Make the fragment invisible: zero font size and transparent color
            hiddenFragment.TextState.FontSize = 0;
            hiddenFragment.TextState.ForegroundColor = Aspose.Pdf.Color.Transparent;

            // Add the fragment to the page's paragraph collection
            page.Paragraphs.Add(hiddenFragment);

            // Save the PDF with the hidden text (optional, can be omitted if only in‑memory processing is needed)
            doc.Save(outputPdfPath);

            // Extract all text fragments with formatting information using TextFragmentAbsorber
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);
            doc.Pages.Accept(absorber);

            // Collect hidden texts based on the criteria used when creating them
            using (StreamWriter writer = new StreamWriter(outputTxtPath, false))
            {
                foreach (TextFragment fragment in absorber.TextFragments)
                {
                    bool isInvisible = fragment.TextState.FontSize == 0 ||
                                       fragment.TextState.ForegroundColor.Equals(Aspose.Pdf.Color.Transparent);
                    if (isInvisible)
                    {
                        writer.WriteLine(fragment.Text);
                    }
                }
            }

            Console.WriteLine($"Hidden text extracted to: {outputTxtPath}");
        }
    }
}
