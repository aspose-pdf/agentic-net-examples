// Modify Annotation Color on a Specific PDF Page
//
// Demonstrates loading a PDF with PdfAnnotationEditor, locating an annotation on page 3, changing
// its color to green, and saving the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to the annotation editor
        using (var editor = new PdfAnnotationEditor())
        {
            editor.BindPdf(inputPath);

            // Page numbers in Aspose.Pdf are 1‑based
            const int targetPageNumber = 3;
            const int targetAnnotationOneBasedIndex = 1; // first annotation on the page

            // Ensure the page exists
            if (editor.Document.Pages.Count < targetPageNumber)
            {
                Console.Error.WriteLine($"Page {targetPageNumber} does not exist in the document.");
                return;
            }

            Page page = editor.Document.Pages[targetPageNumber];

            // Ensure the annotation exists
            if (page.Annotations.Count < targetAnnotationOneBasedIndex)
            {
                Console.Error.WriteLine($"No annotation found at index {targetAnnotationOneBasedIndex} on page {targetPageNumber}.");
                return;
            }

            // Retrieve the annotation (Aspose.Pdf uses 1‑based indexing for Annotations collection as well)
            Annotation annotation = page.Annotations[targetAnnotationOneBasedIndex];

            // Change the annotation colour to green
            annotation.Color = Color.Green; // Aspose.Pdf.Color

            // Save the modified PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
