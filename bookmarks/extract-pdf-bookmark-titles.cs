// Export PDF Bookmark Titles to Text File
//
// Loads a PDF document, recursively traverses its outline (bookmark) collection, and writes each
// bookmark title to a text file while leaving the original PDF unchanged.
//
// Aspose.PDF for .NET 26.12.0 example (Bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "sample.pdf";
        const string txtPath = "titles.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        using (Document doc = new Document(pdfPath))
        using (StreamWriter writer = new StreamWriter(txtPath, false))
        {
            WriteOutlines(doc.Outlines, writer);
        }

        Console.WriteLine($"Bookmark titles written to '{txtPath}'.");
    }

    // Recursively writes outline titles for the root OutlineCollection.
    static void WriteOutlines(OutlineCollection outlines, StreamWriter writer, string indent = "")
    {
        foreach (OutlineItemCollection item in outlines)
        {
            writer.WriteLine($"{indent}{item.Title}");
            if (item.Count > 0)
            {
                // An OutlineItemCollection is its own collection of child items.
                WriteOutlines(item, writer, indent + "  ");
            }
        }
    }

    // Overload that handles a parent OutlineItemCollection (its children are enumerated directly).
    static void WriteOutlines(OutlineItemCollection parent, StreamWriter writer, string indent)
    {
        foreach (OutlineItemCollection child in parent)
        {
            writer.WriteLine($"{indent}{child.Title}");
            if (child.Count > 0)
            {
                WriteOutlines(child, writer, indent + "  ");
            }
        }
    }
}
