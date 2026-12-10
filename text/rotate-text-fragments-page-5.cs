// Rotate Text Fragments on Page 5 of a PDF
//
// Shows how to load a PDF, access page 5, rotate every TextFragment by 90 degrees using
// TextState.Rotation, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "rotated_page5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Verify the document has at least 5 pages (pages are 1‑based)
                if (doc.Pages.Count < 5)
                {
                    Console.Error.WriteLine("Document contains fewer than 5 pages.");
                    return;
                }

                // Access page 5
                Page page5 = doc.Pages[5];

                // Iterate over all paragraphs on page 5
                foreach (var paragraph in page5.Paragraphs)
                {
                    // Only TextFragment objects have a TextState that can be rotated
                    if (paragraph is TextFragment tf)
                    {
                        // Rotate the text fragment by 90 degrees
                        tf.TextState.Rotation = 90;
                    }
                }

                // Save the modified PDF (default PDF format)
                doc.Save(outputPath);
            }

            Console.WriteLine($"Rotated PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}