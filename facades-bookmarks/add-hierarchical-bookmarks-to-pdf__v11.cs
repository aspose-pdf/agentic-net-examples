// Add Parent and Child Bookmarks to PDF
//
// Shows how to load a PDF, create a parent bookmark on page 12 with a child bookmark on page 13,
// and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document pdf = new Document(inputPath);

        // Ensure the required pages exist (pages are 1‑based)
        if (pdf.Pages.Count < 13)
        {
            Console.Error.WriteLine("The PDF does not contain enough pages for the requested bookmarks.");
            return;
        }

        // ----- Create the parent bookmark "Chapter 6" (page 12) -----
        OutlineItemCollection chapter6 = new OutlineItemCollection(pdf.Outlines)
        {
            Title = "Chapter 6",
            // Use a FitExplicitDestination to jump to the whole page
            Destination = new FitExplicitDestination(pdf.Pages[12])
        };
        // Add the parent bookmark to the document's root outline collection
        pdf.Outlines.Add(chapter6);

        // ----- Create the child bookmark "Section 6.1" (page 13) -----
        OutlineItemCollection section61 = new OutlineItemCollection(pdf.Outlines)
        {
            Title = "Section 6.1",
            Destination = new FitExplicitDestination(pdf.Pages[13])
        };
        // Nest the child under the parent
        chapter6.Add(section61);

        // Save the updated PDF
        pdf.Save(outputPath);
        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
