// Customize TOC Line Dash Style in PDF
//
// Shows how to insert a Table of Contents page, configure its line dash style using
// TocInfo.LineDash, and add headings that appear in the TOC before saving the PDF.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Insert a page that will hold the Table of Contents.
            // Position 1 places it after the first page (or as the first page if the document has only one).
            Page tocPage = doc.Pages.Insert(1);

            // Build and configure TocInfo for that page.
            var tocInfo = new TocInfo();
            var title = new TextFragment("Table of Contents");
            title.TextState.FontSize = 20;
            title.TextState.FontStyle = FontStyles.Bold;
            tocInfo.Title = title;                     // Title expects a TextFragment, not a string.
            tocInfo.LineDash = TabLeaderType.Dash;    // Use dash leader for level separators.
            tocInfo.IsShowPageNumbers = true;         // Show page numbers (optional).

            // Assign the TocInfo to the newly created page.
            tocPage.TocInfo = tocInfo;

            // OPTIONAL: add some headings so the TOC actually contains entries.
            // Headings with IsInList = true become TOC entries and are laid out when the document is saved.
            for (int level = 1; level <= 3; level++)
            {
                // Ensure the target page exists.
                int targetPageNumber = Math.Min(level + 1, doc.Pages.Count);
                Page target = doc.Pages[targetPageNumber];

                var heading = new Heading(level)
                {
                    Text = $"Section level {level}",
                    IsInList = true,          // Marks this heading for TOC inclusion.
                    TocPage = tocPage,        // Associate with our TOC page.
                    DestinationPage = target,
                    Top = target.Rect.Height - 40 // Position near the top of the target page.
                };
                tocPage.Paragraphs.Add(heading);
            }

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with custom TOC line dash style to '{outputPath}'.");
    }
}
