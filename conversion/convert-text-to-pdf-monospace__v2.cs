// Convert Text File to PDF with Monospace Font
//
// Reads a local text file line‑by‑line, adds each line as a monospace TextFragment to a PDF,
// handling pagination, and saves the result.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Path to the input text file and the output PDF file
        const string inputPath  = "input.txt";
        const string outputPath = "output.pdf";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Read all lines from the text file
        string[] lines = File.ReadAllLines(inputPath);

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a single page to the document (Pages collection is 1‑based)
            Page page = doc.Pages.Add();

            // Prepare a monospace font (Courier) from the built‑in font repository
            Font monospaceFont = FontRepository.FindFont("Courier");

            // Y‑coordinate for the first line (top margin)
            double yPosition = page.PageInfo.Height - 50; // start 50 points below the top edge
            const double lineHeight = 12; // approximate line height in points

            // Add each line as a separate paragraph (TextFragment) with the monospace font
            foreach (string line in lines)
            {
                // Create a text fragment for the current line
                TextFragment fragment = new TextFragment(line);
                fragment.TextState.Font = monospaceFont;
                fragment.TextState.FontSize = 10; // set a readable font size

                // Position the fragment on the page
                fragment.Position = new Position(50, yPosition); // 50 points left margin
                page.Paragraphs.Add(fragment);

                // Move down for the next line
                yPosition -= lineHeight;
                // If we reach the bottom margin, add a new page
                if (yPosition < 50)
                {
                    page = doc.Pages.Add();
                    yPosition = page.PageInfo.Height - 50;
                }
            }

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF created successfully: {outputPath}");
    }
}