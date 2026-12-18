// Delete a PDF Bookmark by Title
//
// Shows how to load a PDF, remove a bookmark (outline) with a specific title using Aspose.Pdf, and
// save the modified document.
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
        const string outputPath = "removedsummary.pdf";
        const string bookmarkTitle = "Summary";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF, delete the specified bookmark, and save the result.
        using (Document doc = new Document(inputPath))
        {
            // Delete the bookmark (outline) with the given title.
            // OutlineCollection.Delete(string) removes the first outline matching the title.
            doc.Outlines.Delete(bookmarkTitle);

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Bookmark \"{bookmarkTitle}\" removed. Saved as \"{outputPath}\".");
    }
}