// Load PDF, iterate annotations on page 7, extract highlighted fragments via
// TextMarkupAnnotation.GetMarkedTextFragments, and write to output.txt.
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

        using (Document doc = new Document(inputPath))
        {
            // Verify that page 7 exists (pages are 1‑based)
            if (doc.Pages.Count < 7)
            {
                Console.Error.WriteLine("The document contains fewer than 7 pages.");
                return;
            }

            Page page = doc.Pages[7];

            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                // Iterate all annotations on page 7
                foreach (Annotation annotation in page.Annotations)
                {
                    // Process only text markup annotations (e.g., highlights)
                    if (annotation is TextMarkupAnnotation markup)
                    {
                        // Retrieve the text fragments marked by this annotation
                        TextFragmentCollection fragments = markup.GetMarkedTextFragments();

                        // Write each fragment's text to the output file
                        foreach (TextFragment fragment in fragments)
                        {
                            writer.WriteLine(fragment.Text);
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Highlighted text extracted to '{outputPath}'.");
    }
}