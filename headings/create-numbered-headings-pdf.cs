// Create Numbered Headings in a PDF
//
// Shows how to add level‑1 headings with automatic Arabic numbering to a PDF document using
// Aspose.Pdf and then save the file.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // required for TextFragment if needed, but also brings NumberingStyle into scope

class Program
{
    static void Main()
    {
        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // Create three level‑1 headings with automatic decimal numbering
            for (int i = 1; i <= 3; i++)
            {
                string title = i switch
                {
                    1 => "Introduction",
                    2 => "Overview",
                    _ => "Details"
                };

                Heading heading = new Heading(1) // level 1 heading
                {
                    Text = $"Chapter {i} – {title}",
                    IsAutoSequence = true,               // enable automatic sequence numbers
                    Style = NumberingStyle.NumeralsArabic // decimal style (1., 2., 3., …)
                };

                page.Paragraphs.Add(heading);
            }

            // Save the PDF to disk; the using block ensures the document is closed properly
            const string outputPath = "output.pdf";
            doc.Save(outputPath);
            Console.WriteLine($"PDF saved to '{Path.GetFullPath(outputPath)}'");
        }
    }
}