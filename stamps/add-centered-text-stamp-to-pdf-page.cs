// Add Centered Text Stamp to PDF Page
//
// Demonstrates loading a PDF, creating a TextStamp with centered alignment, Arial font size 16,
// adding it to the first page, and saving the document.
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

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a TextStamp with desired properties
            TextStamp textStamp = new TextStamp("Sample Text")
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Top // optional, can be omitted
            };

            // TextState is read‑only; modify its members after construction
            textStamp.TextState.Font = FontRepository.FindFont("Arial");
            textStamp.TextState.FontSize = 16;

            // Add the stamp to the first page (1‑based indexing)
            Page page = doc.Pages[1];
            page.AddStamp(textStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
