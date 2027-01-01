// Replace Image in PDF with PdfContentEditor
//
// Demonstrates how to bind an existing PDF, replace a specific image on a page using
// Aspose.Pdf.Facades.PdfContentEditor, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePdf = "source.pdf";
        const string newImage  = "newImage.jpg";
        const string outputPdf = "revised.pdf";

        if (!File.Exists(sourcePdf))
        {
            Console.Error.WriteLine($"Source PDF not found: {sourcePdf}");
            return;
        }
        if (!File.Exists(newImage))
        {
            Console.Error.WriteLine($"Image file not found: {newImage}");
            return;
        }

        try
        {
            // PdfContentEditor does not implement IDisposable; instantiate directly.
            var editor = new PdfContentEditor();

            // Bind the existing PDF document.
            editor.BindPdf(sourcePdf);

            // Replace the first image on page 1.
            // Correct overload signature: ReplaceImage(int pageNumber, int imageIndex, string imagePath)
            editor.ReplaceImage(1, 1, newImage);

            // Save the modified PDF to a new file.
            editor.Save(outputPdf);

            Console.WriteLine($"Image replaced and PDF saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
