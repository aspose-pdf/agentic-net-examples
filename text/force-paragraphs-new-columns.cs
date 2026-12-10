// Force Paragraphs to Start in New Columns Using FloatingBox
//
// Loads a PDF, wraps each TextFragment in a FloatingBox with IsFirstParagraphInColumn set to true,
// and saves the document so every paragraph begins in a new column.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // TextFragment, FloatingBox, etc.

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate over all pages
            foreach (Page page in doc.Pages)
            {
                // Work with the paragraph collection by index so we can replace items
                for (int i = 0; i < page.Paragraphs.Count; i++)
                {
                    if (page.Paragraphs[i] is TextFragment tf)
                    {
                        // Create a FloatingBox that forces a new column start
                        FloatingBox box = new FloatingBox();
                        box.IsFirstParagraphInColumn = true;
                        // Move the original TextFragment into the box
                        box.Paragraphs.Add(tf);
                        // Replace the original paragraph with the new FloatingBox
                        page.Paragraphs[i] = box;
                    }
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with paragraphs forced to new columns: {outputPath}");
    }
}
