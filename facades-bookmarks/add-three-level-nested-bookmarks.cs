// Add Nested Bookmarks to PDF with PdfBookmarkEditor
//
// Shows how to bind a PDF, build a three‑level bookmark hierarchy (Part A → Chapter A1 → Section
// A1.1) using PdfBookmarkEditor, and save the updated file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "bookmarked_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Bind the PDF to the bookmark editor
            using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
            {
                editor.BindPdf(inputPath);

                // Build the bookmark hierarchy
                Bookmark partA = new Bookmark
                {
                    Title = "Part A",
                    PageNumber = 2,
                    Level = 1,
                    ChildItems = new Bookmarks()
                };

                Bookmark chapterA1 = new Bookmark
                {
                    Title = "Chapter A1",
                    PageNumber = 3,
                    Level = 2,
                    ChildItems = new Bookmarks()
                };

                Bookmark sectionA11 = new Bookmark
                {
                    Title = "Section A1.1",
                    PageNumber = 4,
                    Level = 3
                };

                // Assemble hierarchy
                chapterA1.ChildItems.Add(sectionA11);
                partA.ChildItems.Add(chapterA1);

                // Create the bookmarks in the PDF (recursively adds children)
                editor.CreateBookmarks(partA);

                // Save the result
                editor.Save(outputPath);
            }

            Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
