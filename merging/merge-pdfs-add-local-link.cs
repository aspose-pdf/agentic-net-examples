// Merge PDFs and Add Local Page Link
//
// Shows how to merge two PDF files and create a clickable link on the first page that jumps to the
// third page of the merged document.
//
// Aspose.PDF for .NET 26.11.0 example (Merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string firstPdfPath  = "first.pdf";
        const string secondPdfPath = "second.pdf";
        const string outputPdfPath = "merged_with_link.pdf";

        // Verify input files exist
        if (!File.Exists(firstPdfPath))
        {
            Console.Error.WriteLine($"File not found: {firstPdfPath}");
            return;
        }
        if (!File.Exists(secondPdfPath))
        {
            Console.Error.WriteLine($"File not found: {secondPdfPath}");
            return;
        }

        // Merge the two PDFs using nested using blocks (lifecycle rule)
        using (Document target = new Document(firstPdfPath))
        using (Document source = new Document(secondPdfPath))
        {
            // Append all pages from source to target
            target.Pages.Add(source.Pages);

            // Ensure there are at least three pages after merging
            if (target.Pages.Count < 3)
            {
                Console.Error.WriteLine("Merged document does not contain a third page.");
                return;
            }

            // Create a local link on page 1 that jumps to page 3
            Page pageOne = target.Pages[1]; // 1‑based indexing (global rule)

            // Define the clickable rectangle area (coordinates in points)
            // Adjust llx, lly, urx, ury as needed for your PDF layout
            Aspose.Pdf.Rectangle linkRect = new Aspose.Pdf.Rectangle(100, 500, 200, 550);

            // Create the link annotation
            LinkAnnotation link = new LinkAnnotation(pageOne, linkRect)
            {
                // GoToAction with destination page number 3 (local link)
                Action = new GoToAction(3)
            };

            // Add the annotation to the page's annotation collection
            pageOne.Annotations.Add(link);

            // Save the merged PDF with the link
            target.Save(outputPdfPath);
        }

        Console.WriteLine($"Merged PDF with link saved to '{outputPdfPath}'.");
    }
}