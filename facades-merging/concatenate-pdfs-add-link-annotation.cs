// Concatenate PDFs and Add Internal Link Annotation
//
// Demonstrates how to merge two PDF files using PdfFileEditor, set a unique suffix for temporary
// files, and add a link annotation on page 2 that navigates to page 5 of the merged document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        // Input PDF files to concatenate
        const string firstPdf  = "first.pdf";
        const string secondPdf = "second.pdf";

        // Path for the intermediate merged PDF
        const string mergedPdf = "merged.pdf";

        // Path for the final PDF with the link annotation
        const string finalPdf = "final.pdf";

        // Verify input files exist
        if (!File.Exists(firstPdf) || !File.Exists(secondPdf))
        {
            Console.Error.WriteLine("One or both input PDF files are missing.");
            return;
        }

        // ------------------------------------------------------------
        // 1. Concatenate the two PDFs using PdfFileEditor (non‑disposable)
        // ------------------------------------------------------------
        PdfFileEditor editor = new PdfFileEditor();

        // Set a unique suffix that will be used for temporary files if needed
        editor.UniqueSuffix = "_%NUM%";

        // Concatenate firstPdf and secondPdf into mergedPdf
        // Overload accepts two source files and an output file
        editor.Concatenate(firstPdf, secondPdf, mergedPdf);

        // ------------------------------------------------------------
        // 2. Open the merged PDF, add a link on page 2 that points to page 5
        // ------------------------------------------------------------
        using (Document doc = new Document(mergedPdf))
        {
            // Ensure the document has at least 5 pages after concatenation
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The merged document does not contain enough pages for the link.");
                return;
            }

            // Page 2 (1‑based indexing)
            Page pageTwo = doc.Pages[2];

            // Define a rectangle area for the link annotation (coordinates in points)
            // Fully qualified to avoid ambiguity with System.Drawing.Rectangle
            Aspose.Pdf.Rectangle linkRect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create a link annotation that navigates to page 5
            LinkAnnotation link = new LinkAnnotation(pageTwo, linkRect);

            // Destination page number (1‑based)
            int targetPageNumber = 5;

            // Create a GoTo action pointing to the target page
            link.Action = new GoToAction(targetPageNumber);

            // Add the annotation to page 2
            pageTwo.Annotations.Add(link);

            // Save the final PDF (overwrites or creates finalPdf)
            doc.Save(finalPdf);
        }

        Console.WriteLine($"PDFs concatenated and link added. Output saved to '{finalPdf}'.");
    }
}