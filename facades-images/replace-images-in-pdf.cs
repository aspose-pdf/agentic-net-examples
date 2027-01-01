// Replace Images in PDF Using PdfContentEditor
//
// Shows how to bind a PDF, replace existing images on specific pages, and save the edited document
// with Aspose.Pdf.Facades.PdfContentEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath      = "source.pdf";
        const string outputPath      = "imageEdited.pdf";
        const string replacementImg  = "newImage.jpg";

        // Verify required files exist
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source PDF not found: {sourcePath}");
            return;
        }
        if (!File.Exists(replacementImg))
        {
            Console.Error.WriteLine($"Replacement image not found: {replacementImg}");
            return;
        }

        // Create the PdfContentEditor (does NOT implement IDisposable)
        PdfContentEditor editor = new PdfContentEditor();

        // Bind the source PDF
        editor.BindPdf(sourcePath);

        // Example: replace images on pages 1 and 2 (indices are 1‑based for pages,
        // imageIndex is 0‑based within the page)
        // Adjust the page numbers and image indices as needed for your document.
        try
        {
            // Replace first image on page 1
            editor.ReplaceImage(1, 0, replacementImg);

            // Replace second image on page 2 (if it exists)
            editor.ReplaceImage(2, 1, replacementImg);

            // Save the edited PDF
            editor.Save(outputPath);
            Console.WriteLine($"Edited PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during image replacement: {ex.Message}");
        }
    }
}
