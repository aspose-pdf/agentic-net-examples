// Hide PDF Toolbar and Center Window
//
// Demonstrates how to load a PDF with PdfContentEditor, hide the viewer toolbar, enable window
// centering, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "ToolbarCentered.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfContentEditor does not implement IDisposable, so we instantiate it directly
        PdfContentEditor editor = new PdfContentEditor();

        // Bind the existing PDF document
        editor.BindPdf(inputPath);

        // Hide the toolbar in the viewer
        editor.ChangeViewerPreference(ViewerPreference.HideToolbar);
        // Center the window when the PDF is opened
        editor.ChangeViewerPreference(ViewerPreference.CenterWindow);

        // Save the modified PDF
        editor.Save(outputPath);

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}