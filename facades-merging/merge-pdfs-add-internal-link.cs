// Concatenate PDFs and Add a Local Link Annotation
//
// Shows how to merge two PDF files with PdfFileEditor, then place a link annotation on page 1 that
// jumps to page 4, and save the final document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations; // corrected namespace for actions and annotations

class Program
{
    static void Main()
    {
        // Input PDF files to concatenate
        const string firstPdf  = "first.pdf";
        const string secondPdf = "second.pdf";

        // Path for the intermediate merged PDF
        const string mergedPdf = "merged.pdf";

        // Final output PDF with the local link
        const string outputPdf = "final.pdf";

        // Verify source files exist
        if (!File.Exists(firstPdf) || !File.Exists(secondPdf))
        {
            Console.Error.WriteLine("One or both source PDF files are missing.");
            return;
        }

        // Concatenate the two PDFs using PdfFileEditor (no using block – not IDisposable)
        PdfFileEditor editor = new PdfFileEditor();
        editor.Concatenate(firstPdf, secondPdf, mergedPdf);

        // Load the merged PDF, add a local link from page 1 to page 4, and save
        using (Document doc = new Document(mergedPdf))
        {
            // Ensure the document has at least four pages
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("Merged document does not contain four pages.");
                return;
            }

            // Define a rectangle on page 1 where the link will be placed
            Aspose.Pdf.Rectangle linkRect = new Aspose.Pdf.Rectangle(100, 700, 200, 750);

            // Create a link annotation targeting page 4
            LinkAnnotation link = new LinkAnnotation(doc.Pages[1], linkRect)
            {
                Action = new GoToAction(doc.Pages[4])
            };

            // Add the annotation to page 1
            doc.Pages[1].Annotations.Add(link);

            // Save the final PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF concatenated and link added. Output saved to '{outputPdf}'.");
    }
}
