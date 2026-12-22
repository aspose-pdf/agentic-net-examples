// Extract Highlighted Text from a Specific PDF Page
//
// Loads a PDF, accesses page 5, iterates its annotations, extracts the text fragments marked by
// highlight annotations, and writes them to a text file.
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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 5 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document does not contain page 5.");
                return;
            }

            // Get page 5
            Page page = doc.Pages[5];

            // Open the output text file for writing
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                // Iterate over all annotations on the page
                foreach (Annotation annotation in page.Annotations)
                {
                    // Process only text markup annotations (e.g., highlights)
                    if (annotation is TextMarkupAnnotation textMarkup)
                    {
                        // Retrieve the fragments of text that are marked by the annotation
                        TextFragmentCollection fragments = textMarkup.GetMarkedTextFragments();

                        // Write each fragment's text to the output file
                        foreach (TextFragment fragment in fragments)
                        {
                            writer.WriteLine(fragment.Text);
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Extraction completed. Results saved to '{outputPath}'.");
    }
}