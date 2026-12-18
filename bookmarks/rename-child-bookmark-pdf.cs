// Rename Child Bookmark in PDF
//
// Demonstrates loading a PDF, locating a top‑level bookmark and its child, renaming the child
// bookmark, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "sample.pdf";
        const string outputPath = "childtitle.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Find the top‑level bookmark titled "Chapter Two"
            OutlineItemCollection chapterTwo = null;
            foreach (OutlineItemCollection topItem in doc.Outlines)
            {
                if (topItem.Title == "Chapter Two")
                {
                    chapterTwo = topItem;
                    break;
                }
            }

            if (chapterTwo != null)
            {
                // Within "Chapter Two", locate the child bookmark "Section 2.2"
                foreach (OutlineItemCollection child in chapterTwo)
                {
                    if (child.Title == "Section 2.2")
                    {
                        // Rename the bookmark
                        child.Title = "Section 2.2 Revised";
                        break;
                    }
                }
            }
            else
            {
                Console.Error.WriteLine("Bookmark 'Chapter Two' not found.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved updated PDF as '{outputPath}'.");
    }
}