// Create PDF with Table of Contents and Custom Dash Leaders
//
// Demonstrates how to insert a Table of Contents page, configure three heading levels with custom
// dash separators, and add headings that automatically appear in the TOC using Aspose.Pdf.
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
        const string outputPath = "document_with_toc.pdf";

        // Create a new PDF document.
        using (Document doc = new Document())
        {
            // -----------------------------------------------------------------
            // Insert a placeholder page that will become the Table of Contents.
            // -----------------------------------------------------------------
            Page tocPage = doc.Pages.Insert(1);

            // Configure the TOC information.
            var tocInfo = new TocInfo
            {
                // Title must be a TextFragment, not a string.
                Title = new TextFragment("Table of Contents"),
                // Show page numbers next to the entries.
                IsShowPageNumbers = true,
                // Allocate format entries for three heading levels.
                FormatArrayLength = 3
            };

            // Custom dash (leader) for each level.
            // Level 1 – solid line, Level 2 – dash, Level 3 – dot.
            tocInfo.FormatArray[0].LineDash = TabLeaderType.Solid;
            tocInfo.FormatArray[1].LineDash = TabLeaderType.Dash;
            tocInfo.FormatArray[2].LineDash = TabLeaderType.Dot;

            // Assign the TocInfo to the page that will hold the TOC.
            tocPage.TocInfo = tocInfo;

            // -----------------------------------------------------------------
            // Add sample content with three heading levels.
            // The Heading objects are added to the content pages; setting IsInList = true
            // makes them appear in the TOC defined above.
            // -----------------------------------------------------------------
            // Page 1 – first chapter.
            Page page1 = doc.Pages.Add();
            AddHeading(doc, tocPage, page1, 1, "Chapter 1: Introduction");
            AddHeading(doc, tocPage, page1, 2, "1.1 Overview");
            AddHeading(doc, tocPage, page1, 3, "1.1.1 Details");

            // Page 2 – second chapter.
            Page page2 = doc.Pages.Add();
            AddHeading(doc, tocPage, page2, 1, "Chapter 2: Methods");
            AddHeading(doc, tocPage, page2, 2, "2.1 Data Collection");
            AddHeading(doc, tocPage, page2, 3, "2.1.1 Survey Design");

            // Save the PDF. The TOC page will be automatically laid out during Save.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with Table of Contents saved to '{outputPath}'.");
    }

    /// <summary>
    /// Helper that creates a Heading of the given level, adds it to the target page,
    /// and marks it for inclusion in the TOC.
    /// </summary>
    private static void AddHeading(Document doc, Page tocPage, Page targetPage, int level, string text)
    {
        // Create a heading paragraph.
        var heading = new Heading(level);
        // The visible text is added as a segment.
        heading.Segments.Add(new TextSegment(text));
        // Make the heading appear in the TOC.
        heading.IsInList = true;          // marks it for TOC inclusion
        heading.TocPage = tocPage;        // page that holds the TOC
        heading.DestinationPage = targetPage; // page the heading points to
        // Position the heading near the top of the target page.
        heading.Top = targetPage.Rect.Height - 40; // 40 points from top edge
        // Add the heading to the content page.
        targetPage.Paragraphs.Add(heading);
    }
}
