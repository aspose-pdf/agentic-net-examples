// Concatenate PDFs and Add Internal Link
//
// Shows how to merge two PDF files using PdfFileEditor, set a unique suffix for temporary files,
// and add a clickable link on page 2 that jumps to page 5.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations; // Actions, Destination, GoToAction, Border, etc.

class Program
{
    static void Main()
    {
        const string firstPdfPath = "first.pdf";
        const string secondPdfPath = "second.pdf";
        const string mergedPdfPath = "merged_temp.pdf";
        const string finalPdfPath = "final.pdf";

        // Verify source files exist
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

        // -------------------------------------------------
        // Concatenate using PdfFileEditor (no using block)
        // -------------------------------------------------
        PdfFileEditor editor = new PdfFileEditor();

        // Set a unique suffix pattern for any temporary files the editor may create
        editor.UniqueSuffix = "_%NUM%";

        // Concatenate the two PDFs into a temporary merged file
        editor.Concatenate(firstPdfPath, secondPdfPath, mergedPdfPath);

        // -------------------------------------------------
        // Add a link on page 2 that points to page 5
        // -------------------------------------------------
        using (Document doc = new Document(mergedPdfPath))
        {
            // Ensure the document has at least 5 pages after concatenation
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The merged document does not contain at least 5 pages.");
                return;
            }

            // Define a rectangle where the link will be placed on page 2
            // (llx, lly, urx, ury) – coordinates are in points
            Aspose.Pdf.Rectangle linkRect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create the link annotation on page 2
            LinkAnnotation link = new LinkAnnotation(doc.Pages[2], linkRect);

            // Set the action to go to page 5 (1‑based index)
            link.Action = new GoToAction(doc.Pages[5]);

            // Make the border invisible (set after construction to avoid unassigned variable error)
            link.Border = new Border(link) { Width = 0 };

            // Add the annotation to the page
            doc.Pages[2].Annotations.Add(link);

            // Save the final PDF
            doc.Save(finalPdfPath);
        }

        Console.WriteLine($"PDF concatenated and link added. Output saved to '{finalPdfPath}'.");
    }
}
