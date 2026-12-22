// Remove All Attachments from a PDF
//
// Demonstrates how to open a PDF with PdfContentEditor, delete all embedded attachments, and save
// the cleaned document.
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

        // PdfContentEditor does not implement IDisposable, so we instantiate it directly.
        PdfContentEditor editor = new PdfContentEditor();

        // Load the PDF into the editor.
        editor.BindPdf(inputPath);

        // Remove all embedded attachments.
        editor.DeleteAttachments();

        // Save the PDF without attachments.
        editor.Save(outputPath);

        Console.WriteLine($"Attachments removed. Saved to '{outputPath}'.");
    }
}