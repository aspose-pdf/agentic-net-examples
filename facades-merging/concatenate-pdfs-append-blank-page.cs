// Concatenate PDFs and Append a Blank Page
//
// Demonstrates merging two PDF files with PdfFileEditor, then loading the merged document, adding a
// blank page at the end, and saving the final PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string firstPdf = "first.pdf";
        const string secondPdf = "second.pdf";
        const string mergedPdf = "merged.pdf";
        const string finalPdf = "final.pdf";

        // Ensure source PDFs exist
        if (!File.Exists(firstPdf) || !File.Exists(secondPdf))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // Concatenate the two PDFs using PdfFileEditor (does not implement IDisposable)
        PdfFileEditor editor = new PdfFileEditor();
        editor.Concatenate(firstPdf, secondPdf, mergedPdf);

        // Load the concatenated PDF, add a blank page at the end, and save the result
        using (Document doc = new Document(mergedPdf))
        {
            // Add a new blank page as the last page
            doc.Pages.Add();

            // Save the final PDF
            doc.Save(finalPdf);
        }

        Console.WriteLine($"Merged PDF with an added blank page saved to '{finalPdf}'.");
    }
}