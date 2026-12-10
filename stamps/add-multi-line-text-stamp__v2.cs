// Add Multi-Line Text Stamp to PDF Page
//
// Demonstrates loading a PDF, creating a TextStamp with multi‑line content, positioning it on the
// first page, and saving the stamped document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // for FontRepository and TextState

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "stamped_output.pdf";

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
                // Create a TextStamp with multi‑line content (use \n for line breaks)
                TextStamp textStamp = new TextStamp("First line\nSecond line\nThird line")
                {
                    // Position the stamp on page 1 (pages are 1‑based)
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment   = VerticalAlignment.Top,
                    // Optional: set margins from the top edge
                    TopMargin = 50
                };

                // Customize appearance via the read‑only TextState object
                textStamp.TextState.FontSize = 14;
                textStamp.TextState.Font = FontRepository.FindFont("Arial");
                textStamp.TextState.ForegroundColor = Color.Black;

                // Add the stamp to the first page
                doc.Pages[1].AddStamp(textStamp);

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with text stamp to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
