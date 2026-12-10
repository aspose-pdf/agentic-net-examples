// Merge PDFs and Insert a Blank Page After Page Five
//
// Demonstrates loading two PDF files, merging them into one document, inserting a blank page after
// the fifth page, and saving the result using Aspose.Pdf.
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
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // Load both PDFs and merge them
        using (Document target = new Document(firstPdf))
        using (Document source = new Document(secondPdf))
        {
            // Append all pages from the source document to the target document
            target.Pages.Add(source.Pages);

            // Insert a blank page after page 5 (i.e., at position 6)
            // Ensure the document has at least 5 pages before inserting
            if (target.Pages.Count >= 5)
            {
                // Pages.Insert creates a new empty page at the specified 1‑based index
                target.Pages.Insert(6);
            }
            else
            {
                // If fewer than 5 pages, just add a blank page at the end
                target.Pages.Add();
            }

            // Save the merged PDF with the inserted blank page
            target.Save(outputPdf);
        }

        Console.WriteLine($"Merged PDF saved to '{outputPdf}'.");
    }
}
