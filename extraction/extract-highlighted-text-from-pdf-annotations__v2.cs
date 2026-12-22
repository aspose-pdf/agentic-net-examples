// Load PDF, extract highlighted text from annotations on page 2 using
// TextMarkupAnnotation.GetMarkedTextFragments, and write to output.txt.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 2 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document contains fewer than 2 pages.");
                return;
            }

            Page page = doc.Pages[2]; // page 2

            StringBuilder sb = new StringBuilder();

            // Iterate over all annotations on the page
            foreach (Annotation annotation in page.Annotations)
            {
                // Use Annotation.AnnotationType to identify highlight annotations
                if (annotation.AnnotationType == AnnotationType.Highlight && annotation is TextMarkupAnnotation markup)
                {
                    // Retrieve the text fragments covered by the highlight
                    TextFragmentCollection fragments = markup.GetMarkedTextFragments();

                    foreach (TextFragment fragment in fragments)
                    {
                        sb.AppendLine(fragment.Text);
                    }
                }
            }

            // Write the collected highlighted text to the output file
            File.WriteAllText(outputPath, sb.ToString());
        }

        Console.WriteLine($"Highlighted text extracted to '{outputPath}'.");
    }
}
