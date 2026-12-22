// Load PDF, extract highlighted text from annotation on page 6 using
// TextMarkupAnnotation.GetMarkedTextFragments, and save to output.txt.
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
            // Page indexing in Aspose.Pdf is 1‑based; page 6 is accessed with index 6
            if (doc.Pages.Count < 6)
            {
                Console.Error.WriteLine("The document has fewer than 6 pages.");
                return;
            }

            Page page = doc.Pages[6];
            StringBuilder extractedText = new StringBuilder();

            // Iterate over all annotations on the page
            foreach (Annotation annotation in page.Annotations)
            {
                // We are interested only in text markup annotations (e.g., highlights)
                if (annotation is TextMarkupAnnotation markup &&
                    markup.AnnotationType == AnnotationType.Highlight)
                {
                    // Get the text fragments that are marked by this annotation
                    TextFragmentCollection fragments = markup.GetMarkedTextFragments();

                    // Concatenate the text of each fragment
                    foreach (TextFragment fragment in fragments)
                    {
                        extractedText.Append(fragment.Text);
                    }
                }
            }

            // Save the collected highlighted text to a plain‑text file
            File.WriteAllText(outputTxtPath, extractedText.ToString());
        }

        Console.WriteLine($"Highlighted text from page 6 saved to '{outputTxtPath}'.");
    }
}
