// Merge PDFs and Add Full-Page Link to Last Page
//
// Shows how to merge two PDF documents using Aspose.Pdf, create a link annotation that covers the
// entire first page and points to the last page, and save the combined file.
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
        const string firstPdf = "first.pdf";
        const string secondPdf = "second.pdf";
        const string outputPdf = "merged_with_link.pdf";

        if (!File.Exists(firstPdf) || !File.Exists(secondPdf))
        {
            Console.Error.WriteLine("One or both input files not found.");
            return;
        }

        // Merge the two PDFs
        using (Document target = new Document(firstPdf))
        using (Document source = new Document(secondPdf))
        {
            // Append all pages from source to target
            target.Pages.Add(source.Pages);

            // Create a link that covers the whole first page and points to the last page
            Page firstPage = target.Pages[1];
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(
                firstPage.Rect.LLX,
                firstPage.Rect.LLY,
                firstPage.Rect.URX,
                firstPage.Rect.URY);

            int lastPageNumber = target.Pages.Count;
            GoToAction goTo = new GoToAction(lastPageNumber);

            LinkAnnotation link = new LinkAnnotation(firstPage, rect)
            {
                Action = goTo
            };

            firstPage.Annotations.Add(link);

            // Save the merged document with the link
            target.Save(outputPdf);
        }

        Console.WriteLine($"Merged PDF saved to '{outputPdf}'.");
    }
}