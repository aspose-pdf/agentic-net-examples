// Add Header with Text and Image and Page Numbers to PDF
//
// Demonstrates loading a PDF, inserting a header that contains both text and an image, adding
// automatic page numbers with custom font, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Drawing; // for Image and Position

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string headerImagePath = "header.png";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(headerImagePath))
        {
            Console.Error.WriteLine($"Header image not found: {headerImagePath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Prepare the font to be used for both header text and page numbers
            Font headerFont = FontRepository.FindFont("Arial");
            Font pageNumberFont = FontRepository.FindFont("Arial");

            // Loop through all pages (1‑based indexing)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // ---------- Header: Text ----------
                TextFragment headerText = new TextFragment("Company Report");
                headerText.Position = new Position(50, page.PageInfo.Height - 30); // top‑left corner
                headerText.TextState.Font = headerFont;
                headerText.TextState.FontSize = 14;
                headerText.TextState.ForegroundColor = Aspose.Pdf.Color.Black;
                page.Paragraphs.Add(headerText);

                // ---------- Header: Image ----------
                // Use ImageStamp (core API) because Image no longer has a Position property.
                ImageStamp headerImgStamp = new ImageStamp(headerImagePath)
                {
                    Width = 30,
                    Height = 30,
                    // Align to the top‑right of the page, leaving a margin from the edges.
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Top,
                    XIndent = 50, // distance from the right edge (because of Right alignment)
                    YIndent = 30  // distance from the top edge (because of Top alignment)
                };
                page.AddStamp(headerImgStamp);

                // ---------- Page Number ----------
                // Use PageNumberStamp which automatically increments per page
                PageNumberStamp pageNumStamp = new PageNumberStamp
                {
                    StartingNumber = 1,
                    BottomMargin = 20,
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                // Configure font via TextState (Font and FontSize are writable)
                pageNumStamp.TextState.Font = pageNumberFont;
                pageNumStamp.TextState.FontSize = 12;
                pageNumStamp.TextState.ForegroundColor = Aspose.Pdf.Color.Gray;
                page.AddStamp(pageNumStamp);
            }

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved to '{outputPdfPath}'.");
    }
}
