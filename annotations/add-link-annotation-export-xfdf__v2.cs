// Add Link Annotation and Export Annotations to XFDF
//
// Demonstrates loading a PDF, adding a link annotation to the first page, exporting all link
// annotations to an XFDF file via a FileStream, and saving the modified PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string xfdfPath = "links.xfdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // -------------------------------------------------
            // 1. Add a link annotation to the first page
            // -------------------------------------------------
            Page firstPage = pdfDoc.Pages[1]; // 1‑based indexing

            // Define the rectangle (llx, lly, urx, ury) where the link will appear
            Rectangle linkRect = new Rectangle(100, 700, 300, 720);

            // Create a link annotation that opens a web URL
            LinkAnnotation link = new LinkAnnotation(firstPage, linkRect)
            {
                Action = new GoToURIAction("https://www.example.com")
            };

            // Add the annotation to the page
            firstPage.Annotations.Add(link);

            // -------------------------------------------------
            // 2. Export all link annotations to XFDF via FileStream
            // -------------------------------------------------
            using (FileStream xfdfStream = new FileStream(xfdfPath, FileMode.Create, FileAccess.Write))
            {
                // Export only the annotations to the XFDF stream
                pdfDoc.ExportAnnotationsToXfdf(xfdfStream);
            }

            // -------------------------------------------------
            // 3. Save the modified PDF document
            // -------------------------------------------------
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved to '{outputPdfPath}'.");
        Console.WriteLine($"Link annotations exported to XFDF file '{xfdfPath}'.");
    }
}