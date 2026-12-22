// Extract Highlighted Text from a Specific PDF Page
//
// Loads a PDF, accesses page 9, iterates its annotations, extracts the text of highlight
// (TextMarkup) annotations, and writes the collected fragments to a text file.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 9 pages (1‑based indexing)
            if (doc.Pages.Count < 9)
            {
                Console.Error.WriteLine("The document has fewer than 9 pages.");
                return;
            }

            // Get page 9
            Page page = doc.Pages[9];

            // Prepare a StringWriter to accumulate extracted text
            using (StringWriter sw = new StringWriter())
            {
                // Iterate all annotations on the page
                foreach (Annotation annotation in page.Annotations)
                {
                    // Process only TextMarkupAnnotation (e.g., highlight)
                    if (annotation is TextMarkupAnnotation markup)
                    {
                        // Retrieve the marked text fragments
                        TextFragmentCollection fragments = markup.GetMarkedTextFragments();

                        // Append each fragment's text to the output
                        foreach (TextFragment fragment in fragments)
                        {
                            sw.WriteLine(fragment.Text);
                        }
                    }
                }

                // Write the accumulated text to the output file
                File.WriteAllText(outputPath, sw.ToString());
            }
        }

        Console.WriteLine($"Highlighted text extracted to '{outputPath}'.");
    }
}