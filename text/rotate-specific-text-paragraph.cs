// Rotate Specific Text Paragraph in PDF
//
// Shows how to load a PDF with Aspose.Pdf, find a TextFragment containing a given string, rotate
// that text by 15 degrees, and save the modified document.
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
        const string outputPath = "rotated_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int pageIndex = 1; pageIndex <= doc.Pages.Count; pageIndex++)
            {
                Page page = doc.Pages[pageIndex];

                // Page.Paragraphs holds TextFragment objects
                foreach (TextFragment fragment in page.Paragraphs)
                {
                    if (!string.IsNullOrEmpty(fragment.Text) && fragment.Text.Contains("Header Title"))
                    {
                        // Rotation is expressed in degrees
                        fragment.TextState.Rotation = 15;
                    }
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
