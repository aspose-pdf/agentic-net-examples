// Create Hierarchical Bookmarks with PdfBookmarkEditor
//
// Loads a PDF, builds a parent bookmark whose children each contain two sub‑children, and saves the
// document with the hierarchical bookmark structure.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using System.Drawing; // for TitleColor etc. if needed

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "bookmarked_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Use PdfBookmarkEditor – its surface includes BindPdf, CreateBookmarks, Save, etc.
        using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
        {
            editor.BindPdf(inputPath);

            // Build the bookmark hierarchy using the facade Bookmark class.
            Bookmark parent = new Bookmark
            {
                Title = "Parent Bookmark",
                PageNumber = 1,
                Action = "GoTo",
                // Optional visual settings:
                // TitleColor = Color.Blue,
                // BoldFlag = true,
                // Open = true
            };

            // Initialise the collection that will hold child items.
            parent.ChildItems = new Bookmarks();

            for (int i = 1; i <= 2; i++)
            {
                Bookmark child = new Bookmark
                {
                    Title = $"Child {i}",
                    PageNumber = i + 1,
                    Action = "GoTo"
                };
                child.ChildItems = new Bookmarks();

                for (int j = 1; j <= 2; j++)
                {
                    Bookmark subChild = new Bookmark
                    {
                        Title = $"Child {i} - Sub {j}",
                        PageNumber = i + 1,
                        Action = "GoTo"
                    };
                    child.ChildItems.Add(subChild);
                }

                parent.ChildItems.Add(child);
            }

            // Create the bookmark structure in the PDF. The overload that takes a single Bookmark
            // will recursively add its ChildItems collection.
            editor.CreateBookmarks(parent);

            // Save the modified PDF.
            editor.Save(outputPath);
            editor.Close();
        }

        Console.WriteLine($"PDF with bookmarks saved to '{outputPath}'.");
    }
}
