// Hide PDF Toolbar with PdfContentEditor
//
// Demonstrates how to load a PDF, set the viewer preference to hide the toolbar, and save the
// modified document using Aspose.Pdf's PdfContentEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "ToolbarHidden.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfContentEditor does not implement IDisposable, so no using block
        PdfContentEditor editor = new PdfContentEditor();

        // Load and bind the PDF document
        editor.BindPdf(inputPath);

        // Hide the toolbar in the viewer preferences
        editor.ChangeViewerPreference(ViewerPreference.HideToolbar);

        // Save the modified PDF
        editor.Save(outputPath);

        Console.WriteLine($"PDF saved with hidden toolbar: '{outputPath}'.");
    }
}