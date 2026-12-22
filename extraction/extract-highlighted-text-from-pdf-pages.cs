// Extract Highlighted Text from PDF Pages 2‑4
//
// Loads a PDF, iterates pages 2 through 4, extracts the text of highlight annotations using
// GetMarkedTextFragments, and writes the collected text to an output file.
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

        StringBuilder sb = new StringBuilder();

        // Load PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure we don't exceed the actual page count
            int lastPage = Math.Min(4, doc.Pages.Count);

            // Pages are 1‑based (Aspose.Pdf)
            for (int i = 2; i <= lastPage; i++)
            {
                Page page = doc.Pages[i];

                // Iterate over all annotations on the page
                foreach (Annotation annot in page.Annotations)
                {
                    // Process only highlight text markup annotations
                    if (annot is HighlightAnnotation highlight)
                    {
                        // Get the highlighted text fragments
                        var fragments = highlight.GetMarkedTextFragments();

                        // Append each fragment's text to the output
                        foreach (TextFragment fragment in fragments)
                        {
                            sb.AppendLine(fragment.Text);
                        }
                    }
                }
            }
        }

        // Write the collected highlighted text to the output file
        File.WriteAllText(outputPath, sb.ToString());

        Console.WriteLine($"Highlighted text extracted to '{outputPath}'.");
    }
}
