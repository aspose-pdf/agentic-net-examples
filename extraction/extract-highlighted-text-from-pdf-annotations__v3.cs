// Load PDF, extract highlighted text from all annotations using
// TextMarkupAnnotation.GetMarkedTextFragments, concatenate, and save to output.txt.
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
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            StringBuilder extractedText = new StringBuilder();

            // Iterate over all pages (1‑based indexing)
            for (int pageNum = 1; pageNum <= pdfDoc.Pages.Count; pageNum++)
            {
                Page page = pdfDoc.Pages[pageNum];

                // Iterate over all annotations on the page
                foreach (Annotation annot in page.Annotations)
                {
                    // Process only highlight annotations using the concrete HighlightAnnotation type
                    if (annot is HighlightAnnotation highlight)
                    {
                        // Get the text fragments that are marked by this highlight
                        TextFragmentCollection fragments = highlight.GetMarkedTextFragments();

                        // Concatenate the text of each fragment
                        foreach (TextFragment fragment in fragments)
                        {
                            extractedText.Append(fragment.Text);
                        }
                    }
                }
            }

            // Write the concatenated text to the output file
            File.WriteAllText(outputTxtPath, extractedText.ToString());
        }

        Console.WriteLine($"Highlighted text extracted to '{outputTxtPath}'.");
    }
}
