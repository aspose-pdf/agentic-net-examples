// Rotate Text Paragraphs on First PDF Page
//
// Loads a PDF, iterates over the text fragments on page 1 and sets their rotation to 270 degrees,
// then saves the modified document.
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
            // Aspose.Pdf uses 1‑based page indexing
            Page page = doc.Pages[1];

            // Iterate over all paragraph objects on the first page
            foreach (BaseParagraph para in page.Paragraphs)
            {
                // Rotate only TextFragment instances (the concrete paragraph type that supports rotation)
                if (para is TextFragment tf)
                {
                    // Use the TextState.Rotation property – TextFragment itself does not expose Rotation
                    tf.TextState.Rotation = 270; // rotate 270 degrees clockwise
                }
            }

            // Save the modified document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Rotated PDF saved to '{outputPath}'.");
    }
}
