// Extract Highlighted Text from PDF Annotations
//
// The example loads a PDF, iterates through its pages and annotations, extracts the text marked by
// highlight (text markup) annotations using GetMarkedTextFragments, and saves the collected text to
// a plain‑text file.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            StringBuilder highlightedText = new StringBuilder();

            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Iterate all annotations on the current page
                foreach (Annotation annot in page.Annotations)
                {
                    // Process only text markup annotations (e.g., highlights)
                    if (annot is TextMarkupAnnotation textMarkup)
                    {
                        // Retrieve the fragments of text that are marked by the annotation
                        TextFragmentCollection fragments = textMarkup.GetMarkedTextFragments();

                        // Collect the text from each fragment
                        foreach (TextFragment fragment in fragments)
                        {
                            highlightedText.AppendLine(fragment.Text);
                        }
                    }
                }
            }

            // Save the collected highlighted text to a plain‑text file
            File.WriteAllText(outputPath, highlightedText.ToString());
        }

        Console.WriteLine($"Highlighted text saved to '{outputPath}'.");
    }
}