// Merge PDFs and Add Total Page Count Stamp
//
// Demonstrates how to merge two PDF documents, calculate the combined page count, and place a text
// stamp with that count on the last page before saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string firstPdf  = "first.pdf";
        const string secondPdf = "second.pdf";
        const string outputPdf = "merged_with_stamp.pdf";

        if (!File.Exists(firstPdf) || !File.Exists(secondPdf))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // Merge the two PDFs
        using (Document target = new Document(firstPdf))
        using (Document source = new Document(secondPdf))
        {
            // Add all pages from source to target
            target.Pages.Add(source.Pages);

            // Determine total page count after merge
            int totalPages = target.Pages.Count;

            // Create a text stamp that shows the total page count
            TextStamp pageCountStamp = new TextStamp($"Total pages: {totalPages}");
            pageCountStamp.HorizontalAlignment = HorizontalAlignment.Center;
            pageCountStamp.VerticalAlignment   = VerticalAlignment.Bottom;
            // Use YIndent instead of the non‑existent Margin property
            pageCountStamp.YIndent = 10; // distance from bottom edge

            // Add the stamp to the last page (pages are 1‑based)
            Page lastPage = target.Pages[totalPages];
            lastPage.AddStamp(pageCountStamp);

            // Save the merged PDF with the stamp
            target.Save(outputPdf);
        }

        Console.WriteLine($"Merged PDF with page count stamp saved to '{outputPdf}'.");
    }
}
