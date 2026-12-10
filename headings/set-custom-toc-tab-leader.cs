// Set Custom Tab Leader Style for PDF Table of Contents
//
// Demonstrates how to insert a TOC page, configure a custom tab‑leader (dash) for TOC entries, and
// save the updated PDF using Aspose.Pdf.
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
            // Insert a page that will hold the Table of Contents (position 1).
            Page tocPage = doc.Pages.Insert(1);

            // Create and configure TocInfo for that page.
            var tocInfo = new TocInfo();

            // Optional: set a title for the TOC.
            var title = new TextFragment("Table of Contents");
            title.TextState.FontSize = 18;
            title.TextState.FontStyle = FontStyles.Bold;
            tocInfo.Title = title;

            // Set the tab‑leader style. Only predefined types are supported.
            tocInfo.LineDash = TabLeaderType.Dash; // Solid, Dash, Dot, None
            tocInfo.IsShowPageNumbers = true;

            // Assign the TocInfo to the newly inserted page.
            tocPage.TocInfo = tocInfo;

            // Add sample headings that will become TOC entries.
            for (int level = 1; level <= 3; level++)
            {
                // Ensure a target page exists for the heading.
                int targetPageNumber = Math.Min(level + 2, doc.Pages.Count);
                Page targetPage = doc.Pages[targetPageNumber];

                var heading = new Heading(level)
                {
                    Text = $"Section {level}",
                    IsInList = true,          // Marks it as a TOC entry.
                    TocPage = tocPage,        // Associates it with our TOC page.
                    DestinationPage = targetPage,
                    Top = targetPage.Rect.Height - 50 // Position near the top of the target page.
                };

                // Add the heading to the TOC page (it will be laid out on Save).
                tocPage.Paragraphs.Add(heading);
            }

            // Save the modified document.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with custom TOC tab leader to '{outputPath}'.");
    }
}
