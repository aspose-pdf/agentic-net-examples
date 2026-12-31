// Create PDF with Hidden Toolbar
//
// Demonstrates how to create a PDF, add a blank page, set the viewer preference to hide the
// toolbar, and save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "ToolbarHidden.pdf";

        // Create a new PDF document with a single blank page
        var doc = new Document();
        doc.Pages.Add();

        // Set viewer preference to hide the toolbar (document‑level property)
        doc.HideToolBar = true;

        // Save the PDF
        doc.Save(outputPath);

        Console.WriteLine($"PDF saved with hidden toolbar: {outputPath}");
    }
}
