// Load PDF, extract highlighted text from annotations on pages 1 to 5 using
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

        // Load the PDF document inside a using block for proper disposal
        using (Document doc = new Document(inputPath))
        {
            // Determine the last page to process (pages 1‑5 or fewer if the document is shorter)
            int lastPage = Math.Min(5, doc.Pages.Count);

            // Open the output text file for writing
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                // Iterate pages using 1‑based indexing
                for (int i = 1; i <= lastPage; i++)
                {
                    Page page = doc.Pages[i];

                    // Examine each annotation on the page
                    foreach (Annotation annot in page.Annotations)
                    {
                        // Process only highlight annotations
                        if (annot is TextMarkupAnnotation markup && annot.AnnotationType == AnnotationType.Highlight)
                        {
                            // Retrieve the text fragments marked by the highlight
                            var fragments = markup.GetMarkedTextFragments();

                            // Write each fragment's text to the output file
                            foreach (TextFragment fragment in fragments)
                            {
                                writer.WriteLine(fragment.Text);
                            }
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Highlighted text extracted to '{outputPath}'.");
    }
}
