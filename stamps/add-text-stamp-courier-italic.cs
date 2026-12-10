// Add Text Stamp with Courier New Italic to PDF Page
//
// Demonstrates loading a PDF, creating a TextStamp with a Courier New italic font at size 18,
// applying it to the first page, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // for TextState, FontRepository, FontStyles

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

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Prepare the text formatting via TextState (core API)
                TextState textState = new TextState
                {
                    Font = FontRepository.FindFont("Courier New"), // font name
                    FontSize = 18,
                    FontStyle = FontStyles.Italic
                };

                // Create a TextStamp with the desired text and formatting
                TextStamp stamp = new TextStamp("Sample Text", textState);

                // Add the stamp to the first page (pages are 1‑based)
                doc.Pages[1].AddStamp(stamp);

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"TextStamp added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
