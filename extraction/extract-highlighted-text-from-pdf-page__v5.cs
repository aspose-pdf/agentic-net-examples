// Extract Highlighted Text from a PDF Page
//
// Loads a PDF, iterates over text markup annotations on page 16, extracts the highlighted text
// fragments, and saves the combined result to a text file.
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

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdfPath))
        {
            // Page indexing in Aspose.Pdf is 1‑based.
            const int targetPageNumber = 16;
            if (targetPageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Document has only {doc.Pages.Count} pages.");
                return;
            }

            Page page = doc.Pages[targetPageNumber];
            StringBuilder extractedText = new StringBuilder();

            // Iterate over all annotations on the page.
            foreach (Annotation annot in page.Annotations)
            {
                // We are interested only in text markup annotations (e.g., Highlight).
                if (annot is TextMarkupAnnotation textMarkup)
                {
                    // Get the fragments of text that are marked by this annotation.
                    TextFragmentCollection fragments = textMarkup.GetMarkedTextFragments();

                    // Concatenate the text of each fragment.
                    foreach (TextFragment fragment in fragments)
                    {
                        extractedText.Append(fragment.Text);
                    }
                }
            }

            // Write the collected highlighted text to the output file.
            File.WriteAllText(outputTxtPath, extractedText.ToString());
        }

        Console.WriteLine($"Highlighted text from page {16} saved to '{outputTxtPath}'.");
    }
}