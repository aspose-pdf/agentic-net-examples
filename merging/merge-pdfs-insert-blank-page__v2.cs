// Merge PDFs and Insert Blank Page Before Last Page
//
// Demonstrates how to merge two PDF documents using Aspose.Pdf, insert a blank page before the
// final page, and save the combined file.
//
// Aspose.PDF for .NET 26.11.0 example (Merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string firstPdf = "first.pdf";
        const string secondPdf = "second.pdf";
        const string outputPdf = "merged_with_blank.pdf";

        if (!File.Exists(firstPdf) || !File.Exists(secondPdf))
        {
            Console.Error.WriteLine("One or both input files are missing.");
            return;
        }

        // Merge the two PDFs
        using (Document target = new Document(firstPdf))
        using (Document source = new Document(secondPdf))
        {
            // Append all pages from source to target
            target.Pages.Add(source.Pages);

            // Insert a blank page before the last page
            // Pages are 1‑based; Insert(position) creates a new empty page at the given position.
            // Inserting at target.Pages.Count places the new page before the current last page.
            target.Pages.Insert(target.Pages.Count);

            // Save the result
            target.Save(outputPdf);
        }

        Console.WriteLine($"Merged PDF with blank page saved to '{outputPdf}'.");
    }
}
