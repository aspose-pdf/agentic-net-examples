// Create Custom Table of Contents with Prefix and No Page Numbers
//
// Demonstrates how to insert a manual Table of Contents page into an existing PDF, add entries with
// a custom "Sec." prefix, hide page numbers, and link each entry to its target page using
// Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_with_toc.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the existing PDF
            Document doc = new Document(inputPath);

            // ---------------------------------------------------------------------
            // Create a manual Table of Contents page (first page of the document)
            // ---------------------------------------------------------------------
            // Insert a new blank page at the beginning
            Page tocPage = doc.Pages.Insert(1);

            // Title of the TOC
            TextFragment title = new TextFragment("Table of Contents");
            title.TextState.FontSize = 20;
            title.TextState.FontStyle = FontStyles.Bold;
            title.TextState.HorizontalAlignment = HorizontalAlignment.Center;
            tocPage.Paragraphs.Add(title);
            // Add a little vertical space after the title
            tocPage.Paragraphs.Add(new TextFragment("\n"));

            // Define the entries you want in the TOC (title and destination page index)
            var entries = new (string Title, int PageNumber)[]
            {
                ("Introduction", 2),          // after inserting TOC, original page 1 becomes 2
                ("Chapter 1", 4),            // adjust according to your document layout
                ("Conclusion", doc.Pages.Count) // last page (already includes TOC page)
            };

            const string prefix = "Sec."; // custom prefix

            foreach (var (entryTitle, targetPage) in entries)
            {
                // Build the visible text: prefix + space + title (no page number as required)
                string visibleText = $"{prefix} {entryTitle}";

                TextFragment entryFragment = new TextFragment(visibleText);
                entryFragment.TextState.FontSize = 12;
                entryFragment.TextState.ForegroundColor = Color.Blue;
                entryFragment.TextState.Underline = true;
                // Add the fragment to the TOC page
                tocPage.Paragraphs.Add(entryFragment);

                // Create a link annotation that jumps to the target page when clicked
                // The rectangle of the annotation is taken from the TextFragment's position
                LinkAnnotation link = new LinkAnnotation(tocPage, entryFragment.Rectangle)
                {
                    Action = new GoToAction(doc.Pages[targetPage])
                };
                tocPage.Annotations.Add(link);

                // Add a line break after each entry
                tocPage.Paragraphs.Add(new TextFragment("\n"));
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
