// Add Bates Numbering to PDF Pages
//
// Shows how to load a PDF, generate sequential Bates numbers, stamp each page with the number, and
// save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Artifacts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "bates_numbered.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Settings for Bates numbering
        const string prefix      = "Page ";
        const string suffix      = "";
        const int    startNumber = 1;      // first Bates number
        const int    digits      = 4;      // zero‑pad to 4 digits
        const float  fontSize    = 12f;
        const float  bottomMargin = 10f;   // distance from bottom edge

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Iterate over all pages (1‑based indexing)
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    // Compute the Bates number for this page
                    int number = startNumber + (i - 1);
                    string numberStr = number.ToString().PadLeft(digits, '0');
                    string stampText = $"{prefix}{numberStr}{suffix}";

                    // Create a TextStamp for the current page
                    TextStamp textStamp = new TextStamp(stampText)
                    {
                        // Positioning
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment   = VerticalAlignment.Bottom,
                        BottomMargin        = bottomMargin
                    };

                    // Appearance – modify the read‑only TextState object
                    textStamp.TextState.FontSize = fontSize;
                    textStamp.TextState.Font = FontRepository.FindFont("Arial");
                    textStamp.TextState.ForegroundColor = Color.Black;

                    // Add the stamp to the page
                    doc.Pages[i].AddStamp(textStamp);
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Bates numbering added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
