// Load PDF, extract highlighted text from annotations on pages 12 to 14 using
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

        try
        {
            using (Document doc = new Document(inputPath))
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                // Pages are 1‑based; process pages 12‑14 if they exist
                for (int pageNum = 12; pageNum <= 14 && pageNum <= doc.Pages.Count; pageNum++)
                {
                    Page page = doc.Pages[pageNum];

                    // Iterate over all annotations on the page
                    foreach (Annotation annot in page.Annotations)
                    {
                        // Only handle text markup annotations (e.g., highlights)
                        if (annot is TextMarkupAnnotation textMarkup)
                        {
                            // Retrieve the text fragments marked by this annotation
                            TextFragmentCollection fragments = textMarkup.GetMarkedTextFragments();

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
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}