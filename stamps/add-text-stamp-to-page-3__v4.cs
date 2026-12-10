// Add Text Stamp to Page 3 of a PDF
//
// Demonstrates loading a PDF, creating a teal-colored TextStamp with left‑horizontal and
// middle‑vertical alignment, adding it to the third page, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // for TextState, FontRepository, Color

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string stampText  = "Sample Text";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document has at least three pages (1‑based indexing)
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document contains fewer than 3 pages.");
                return;
            }

            // Prepare a TextState with the desired colour (Teal)
            TextState txtState = new TextState
            {
                // Font can be left default; you may set it explicitly if required
                ForegroundColor = Color.Teal
            };

            // Create a TextStamp with the required alignment and colour
            TextStamp textStamp = new TextStamp(stampText, txtState)
            {
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment   = VerticalAlignment.Center // "Center" is the correct enum member
            };

            // Add the stamp to page 3 (1‑based index)
            Page page = doc.Pages[3];
            page.AddStamp(textStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
