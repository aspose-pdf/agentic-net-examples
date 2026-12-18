// Remove All Bookmarks from a PDF
//
// Shows how to load a PDF with Aspose.Pdf, iterate through its outline collection to delete every
// bookmark, and save the modified document.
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
        const string outputPath = "nobookmarks.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF, delete all bookmarks, and save the result.
        using (Document doc = new Document(inputPath))
        {
            // The Delete method that accepts an OutlineItemCollection is not available in
            // all Aspose.Pdf versions. Use the string‑based overload: delete by title.
            while (doc.Outlines.Count > 0)
            {
                // OutlineCollection is 1‑based.
                string title = doc.Outlines[1].Title;
                doc.Outlines.Delete(title);
            }

            // Save the modified document.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks removed. Saved as '{outputPath}'.");
    }
}
