// Update PDF Bookmark Destination to a Specific Page
//
// Loads a PDF, finds the bookmark named "References", changes its destination to page 48, and saves
// the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Bookmarks), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "sample.pdf";
        const string outputPath = "refupdated.pdf";
        const string bookmarkTitle = "References";
        const int targetPageNumber = 48;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Find the bookmark in the document's outline tree
            OutlineItemCollection? bookmark = FindBookmark(doc.Outlines, bookmarkTitle);
            if (bookmark != null)
            {
                // Ensure the requested page exists (pages are 1‑based)
                if (targetPageNumber >= 1 && targetPageNumber <= doc.Pages.Count)
                {
                    // Set the bookmark's action to go to the desired page
                    bookmark.Action = new GoToAction(doc.Pages[targetPageNumber]);
                }
                else
                {
                    Console.Error.WriteLine($"Page {targetPageNumber} is out of range.");
                }
            }
            else
            {
                Console.Error.WriteLine($"Bookmark \"{bookmarkTitle}\" not found.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Bookmark updated and saved to '{outputPath}'.");
    }

    // Recursive search for a bookmark by title. The outline hierarchy can be traversed
    // because both Document.Outlines and an OutlineItemCollection implement IEnumerable<OutlineItemCollection>.
    static OutlineItemCollection? FindBookmark(IEnumerable<OutlineItemCollection> collection, string title)
    {
        foreach (OutlineItemCollection item in collection)
        {
            if (item.Title == title)
                return item;

            // Recursively search the children of the current item
            OutlineItemCollection? found = FindBookmark(item, title);
            if (found != null)
                return found;
        }
        return null;
    }
}
