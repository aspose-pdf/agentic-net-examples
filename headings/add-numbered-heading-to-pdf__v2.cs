// Add Numbered Heading to PDF
//
// Loads an existing PDF, creates a level‑1 Heading with Roman numeral numbering, inserts it at the
// start of the first page, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure there is at least one page to work with
            Page page = doc.Pages.Count > 0 ? doc.Pages[1] : doc.Pages.Add();

            // Create a heading that will serve as the document title
            // Heading is the correct type for numbered headings in Aspose.Pdf.Text
            Heading heading = new Heading(1) // level 1 heading
            {
                Text = "Chapter 1: Introduction",
                IsAutoSequence = true,
                // Set the numbering style – use the full enum name
                Style = NumberingStyle.NumeralsRomanUppercase // I, II, III ...
            };

            // Insert the heading at the beginning of the page's content
            page.Paragraphs.Insert(1, heading);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
