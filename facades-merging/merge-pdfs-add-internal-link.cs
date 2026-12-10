// Merge PDFs and Add Internal Link Annotation
//
// Demonstrates how to concatenate two PDF files using PdfFileEditor, then load the merged document,
// create a link annotation on page 1 that navigates to page 4, and save the result.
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
        const string firstPdf  = "first.pdf";
        const string secondPdf = "second.pdf";
        const string mergedPdf = "merged.pdf";
        const string outputPdf = "final.pdf";

        // Verify source files exist
        if (!File.Exists(firstPdf) || !File.Exists(secondPdf))
        {
            Console.Error.WriteLine("One or both source PDF files are missing.");
            return;
        }

        // Concatenate PDFs using PdfFileEditor (no using block – PdfFileEditor is not IDisposable)
        PdfFileEditor editor = new PdfFileEditor();
        editor.Concatenate(firstPdf, secondPdf, mergedPdf);

        // Load the concatenated document
        using (Document doc = new Document(mergedPdf))
        {
            // Ensure the document has at least four pages
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The merged document does not contain four pages.");
                return;
            }

            // Create a rectangle area on page 1 where the link will be placed
            Aspose.Pdf.Rectangle linkRect = new Aspose.Pdf.Rectangle(100, 700, 200, 750);

            // Create a link annotation that points to page 4 (1‑based index)
            LinkAnnotation link = new LinkAnnotation(doc.Pages[1], linkRect);
            link.Action = new GoToAction(4); // Navigate to page 4

            // Add the annotation to page 1
            doc.Pages[1].Annotations.Add(link);

            // Save the final PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF concatenated and link added. Output saved to '{outputPdf}'.");
    }
}