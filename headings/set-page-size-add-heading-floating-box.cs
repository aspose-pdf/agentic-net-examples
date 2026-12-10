// Set Page Size, Add Heading, and Insert Floating Box
//
// Demonstrates how to change a PDF page to A4 size, add a styled heading, place a floating
// side‑note box, and save the document using Aspose.Pdf.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        using (Document doc = File.Exists(inputPath) ? new Document(inputPath) : new Document())
        {
            // Ensure the document has at least one page.
            if (doc.Pages.Count == 0)
                doc.Pages.Add();

            // -------------------------------------------------
            // 1. Set page size (A4) for the first page.
            // -------------------------------------------------
            Page firstPage = doc.Pages[1];
            // Use PageInfo to define the size – A4 dimensions are defined in PageSize.
            firstPage.PageInfo.Width = PageSize.A4.Width;
            firstPage.PageInfo.Height = PageSize.A4.Height;

            // -------------------------------------------------
            // 2. Add a heading.
            // -------------------------------------------------
            TextFragment heading = new TextFragment("Chapter 1 – Introduction");
            heading.TextState.FontSize = 24;
            heading.TextState.FontStyle = FontStyles.Bold;
            heading.TextState.Font = FontRepository.FindFont("Arial");
            // NumberingStyle is not available in the core TextFragmentState for all versions, so it is omitted.
            firstPage.Paragraphs.Add(heading);

            // -------------------------------------------------
            // 3. Add a floating box (side note) to the page.
            // -------------------------------------------------
            // FloatingBox constructor requires width and height.
            FloatingBox floatBox = new FloatingBox(150, 100)
            {
                Left = 50,
                // Top is measured from the top of the page. To place the box 400 points from the bottom,
                // calculate Top = page height - desired bottom offset.
                Top = firstPage.PageInfo.Height - 400
            };

            TextFragment boxText = new TextFragment("This is a floating side note.")
            {
                TextState = { FontSize = 12, Font = FontRepository.FindFont("Arial") }
            };
            floatBox.Paragraphs.Add(boxText);
            firstPage.Paragraphs.Add(floatBox);

            // -------------------------------------------------
            // 4. Save the modified PDF.
            // -------------------------------------------------
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
