// Add Figure Bookmark under Appendix A in PDF
//
// Loads a PDF, ensures it has at least 23 pages, creates (or finds) a parent bookmark "Appendix A"
// and adds a child bookmark "Figure 1" that points to page 23, then saves the result.
//
// Aspose.PDF for .NET 26.12.0 example (Bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "sample.pdf";
        const string outputPath = "figbookmark.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 23 pages (1‑based indexing)
            if (doc.Pages.Count < 23)
            {
                Console.Error.WriteLine("The document does not contain page 23.");
                return;
            }

            // Find (or create) the parent bookmark "Appendix A"
            OutlineItemCollection parentBookmark = null;
            foreach (OutlineItemCollection item in doc.Outlines)
            {
                if (item.Title == "Appendix A")
                {
                    parentBookmark = item;
                    break;
                }
            }

            if (parentBookmark == null)
            {
                parentBookmark = new OutlineItemCollection(doc.Outlines)
                {
                    Title = "Appendix A"
                };
                doc.Outlines.Add(parentBookmark);
            }

            // Create the child bookmark "Figure 1" that points to page 23
            var child = new OutlineItemCollection(doc.Outlines)
            {
                Title = "Figure 1",
                Destination = new XYZExplicitDestination(doc.Pages[23], 0, 0, 1) // left=0, top=0, zoom=1
            };
            parentBookmark.Add(child);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
