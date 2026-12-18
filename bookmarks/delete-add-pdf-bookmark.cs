// Delete and Add Top-Level PDF Bookmark
//
// Demonstrates how to load a PDF, remove an existing bookmark, create a new top‑level bookmark that
// points to page 1, and save the updated document.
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
        const string outputPath = "dedicationrestored.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Find and remove the bookmark titled "Dedication Updated"
            OutlineItemCollection bookmarkToRemove = null;
            foreach (OutlineItemCollection item in doc.Outlines)
            {
                if (item.Title == "Dedication Updated")
                {
                    bookmarkToRemove = item;
                    break;
                }
            }
            if (bookmarkToRemove != null)
                doc.Outlines.Remove(bookmarkToRemove);

            // Add a new top‑level bookmark "Dedication" that points to page 1
            OutlineItemCollection newBookmark = new OutlineItemCollection(doc.Outlines)
            {
                Title = "Dedication",
                Action = new GoToAction(doc.Pages[1]) // page numbers are 1‑based
            };
            doc.Outlines.Add(newBookmark);

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved restored PDF to '{outputPath}'.");
    }
}