// Extract Highlighted Text from PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, iterating through highlight annotations on each page,
// retrieving the marked text fragments, concatenating them, and saving the result to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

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
        const string outputTxtPath = "output.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            StringBuilder allHighlightedText = new StringBuilder();

            // Iterate pages (1‑based indexing)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Iterate all annotations on the page
                foreach (Annotation annotation in page.Annotations)
                {
                    // Process only highlight annotations (derived from TextMarkupAnnotation)
                    if (annotation is HighlightAnnotation highlight)
                    {
                        // Get the text fragments that were marked by the highlight
                        TextFragmentCollection fragments = highlight.GetMarkedTextFragments();

                        // Concatenate the text of each fragment
                        foreach (TextFragment fragment in fragments)
                        {
                            if (!string.IsNullOrEmpty(fragment.Text))
                            {
                                allHighlightedText.Append(fragment.Text);
                                allHighlightedText.Append(' '); // optional separator
                            }
                        }
                    }
                }
            }

            // Write the concatenated highlighted text to the output file
            File.WriteAllText(outputTxtPath, allHighlightedText.ToString().Trim());
            Console.WriteLine($"Extracted highlighted text saved to '{outputTxtPath}'.");
        }
    }
}