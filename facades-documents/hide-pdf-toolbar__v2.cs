// Remove Toolbar from PDF using PdfContentEditor
//
// Shows how to load a PDF with Aspose.Pdf.Facades.PdfContentEditor, hide the viewer toolbar via
// ChangeViewerPreference, and save the modified file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "ToolbarRemoved.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfContentEditor does not implement IDisposable; instantiate directly.
        PdfContentEditor editor = new PdfContentEditor();

        // Bind the source PDF.
        editor.BindPdf(inputPath);

        // Hide the toolbar via viewer preferences.
        // The ChangeViewerPreference method accepts only the preference enum.
        editor.ChangeViewerPreference(ViewerPreference.HideToolbar);

        // Save the modified PDF.
        editor.Save(outputPath);

        Console.WriteLine($"PDF saved without toolbar to '{outputPath}'.");
    }
}
