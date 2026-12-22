// Remove All Attachments from a PDF
//
// Shows how to open a PDF with Aspose.Pdf.Facades.PdfContentEditor, delete every embedded
// attachment, and save the cleaned document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_no_attachments.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // PdfContentEditor does not implement IDisposable; instantiate directly.
            PdfContentEditor editor = new PdfContentEditor();

            // Load the PDF file.
            editor.BindPdf(inputPath);

            // Remove all file attachments from the PDF.
            editor.DeleteAttachments();

            // Save the resulting PDF without attachments.
            editor.Save(outputPath);

            Console.WriteLine($"Attachments removed. Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}