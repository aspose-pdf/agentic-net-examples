// Create Parent and Child Bookmarks in PDF
//
// Loads a PDF, adds a parent bookmark "Index" on page 50 and a child bookmark "A-Z" on page 51,
// then saves the result as a new file.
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
        const string outputPath = "index.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Create a parent bookmark "Index" that jumps to page 50.
            OutlineItemCollection parent = new OutlineItemCollection(doc.Outlines)
            {
                Title = "Index",
                Action = new GoToAction(doc.Pages[50])
            };
            doc.Outlines.Add(parent);

            // Create a child bookmark "A-Z" that jumps to page 51.
            OutlineItemCollection child = new OutlineItemCollection(doc.Outlines)
            {
                Title = "A-Z",
                Action = new GoToAction(doc.Pages[51])
            };
            parent.Add(child);

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
