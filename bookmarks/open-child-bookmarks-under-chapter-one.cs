// Open Child Bookmarks Under a Specific Outline
//
// Loads a PDF, finds the bookmark titled "Chapter One", sets the Open property of all its direct
// child bookmarks to true, and saves the result as a new file.
//
// Aspose.PDF for .NET 26.12.0 example (Bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "sample.pdf";
        const string outputPath = "childopen.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Locate the bookmark titled "Chapter One"
            OutlineItemCollection chapterOne = FindOutlineByTitle(doc.Outlines, "Chapter One");
            if (chapterOne != null)
            {
                // Set Open = true for all direct child bookmarks
                foreach (OutlineItemCollection child in chapterOne)
                {
                    child.Open = true;
                }
            }
            else
            {
                Console.WriteLine("Bookmark 'Chapter One' not found.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved file with child bookmarks opened: {outputPath}");
    }

    // Recursively searches an OutlineCollection for an item with the specified title
    static OutlineItemCollection FindOutlineByTitle(OutlineCollection outlines, string title)
    {
        foreach (OutlineItemCollection item in outlines)
        {
            if (string.Equals(item.Title, title, StringComparison.OrdinalIgnoreCase))
                return item;

            // Search children of this item
            OutlineItemCollection found = FindOutlineByTitle(item, title);
            if (found != null)
                return found;
        }
        return null;
    }

    // Overload that searches within an OutlineItemCollection (i.e., its children)
    static OutlineItemCollection FindOutlineByTitle(OutlineItemCollection parent, string title)
    {
        foreach (OutlineItemCollection child in parent)
        {
            if (string.Equals(child.Title, title, StringComparison.OrdinalIgnoreCase))
                return child;

            OutlineItemCollection deeper = FindOutlineByTitle(child, title);
            if (deeper != null)
                return deeper;
        }
        return null;
    }
}