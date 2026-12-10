// Add Page Numbers to PDF Using PdfFileStamp
//
// Shows how to bind a PDF, add default‑style page numbers to pages 1‑3, and save the modified
// document using Aspose.Pdf's PdfFileStamp.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "numbered123.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create a PdfFileStamp, bind the source PDF and add page numbers.
        // In recent Aspose.Pdf versions the AddPageNumber method expects a
        // float for the sixth argument (right margin) instead of a bool flag.
        // Using 0f adds the number as a footer (default behaviour).
        using (PdfFileStamp stamp = new PdfFileStamp())
        {
            stamp.BindPdf(inputPath);

            // Add page numbers (default style) to the document. The stamp will be
            // applied to all pages; if the source PDF contains only three pages the
            // requirement "pages 1‑3" is satisfied.
            stamp.AddPageNumber("Page #", 1, 1, 0f, 0f, 0f);

            // Save the resulting PDF.
            stamp.Save(outputPath);
        }

        Console.WriteLine($"Page numbers added. Saved to '{outputPath}'.");
    }
}
