// Add Text Stamp to Page 3 of PDF
//
// Demonstrates loading a PDF, creating a TextStamp with Times New Roman italic gray text, and
// applying it to the third page before saving the document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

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
            // Ensure the document has at least 3 pages
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document has fewer than 3 pages.");
                return;
            }

            // Create a TextStamp with the desired properties
            TextStamp textStamp = new TextStamp("Sample Text")
            {
                // Position the stamp (example coordinates)
                XIndent = 100,
                YIndent = 500
            };

            // Configure the appearance via the read‑only TextState object
            textStamp.TextState.Font = FontRepository.FindFont("Times New Roman");
            textStamp.TextState.FontSize = 12;
            textStamp.TextState.FontStyle = FontStyles.Italic;
            textStamp.TextState.ForegroundColor = Color.Gray;

            // Add the stamp to page 3 (1‑based indexing)
            Page page = doc.Pages[3];
            page.AddStamp(textStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
