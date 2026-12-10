// Concatenate PDFs and Append a Blank Page
//
// Demonstrates merging two PDF files with PdfFileEditor, then loading the merged document, adding a
// blank page at the end, and saving the final PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdf1 = "first.pdf";
        const string pdf2 = "second.pdf";
        const string mergedPath = "merged.pdf";
        const string finalPath = "final.pdf";

        // Ensure source PDFs exist
        if (!File.Exists(pdf1) || !File.Exists(pdf2))
        {
            Console.Error.WriteLine("One or both input PDF files not found.");
            return;
        }

        // Concatenate the two PDFs using PdfFileEditor (not disposable, so no using)
        PdfFileEditor editor = new PdfFileEditor();
        editor.Concatenate(pdf1, pdf2, mergedPath);

        // Load the concatenated PDF, insert a blank page at the end, and save
        using (Document doc = new Document(mergedPath))
        {
            // Add a new blank page as the last page
            doc.Pages.Add();

            // Save the final document
            doc.Save(finalPath);
        }

        Console.WriteLine($"Merged PDF with blank page saved to '{finalPath}'.");
    }
}