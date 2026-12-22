// Extract Highlighted Text from a Specific PDF Page
//
// Loads a PDF, checks for at least 11 pages, extracts the text marked by highlight annotations on
// page 11, and saves the concatenated result to a text file.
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

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Ensure the PDF has at least 11 pages (1‑based indexing)
                if (doc.Pages.Count < 11)
                {
                    Console.Error.WriteLine("PDF contains fewer than 11 pages.");
                    return;
                }

                Page page = doc.Pages[11];
                var sb = new StringBuilder();

                // Iterate over annotations on page 11
                foreach (Annotation annot in page.Annotations)
                {
                    // Process only highlight annotations
                    if (annot is TextMarkupAnnotation textMarkup &&
                        annot.AnnotationType == AnnotationType.Highlight)
                    {
                        // Extract the text fragments that are marked by the highlight
                        foreach (TextFragment fragment in textMarkup.GetMarkedTextFragments())
                        {
                            sb.Append(fragment.Text);
                        }
                    }
                }

                // Save the concatenated highlighted text to a text file
                File.WriteAllText(outputPath, sb.ToString());
                Console.WriteLine($"Highlighted text extracted to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
