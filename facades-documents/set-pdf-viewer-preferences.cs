// Set PDF Viewer Preferences (Center Window & Hide Menu Bar) with PdfContentEditor
//
// Demonstrates how to bind a PDF with PdfContentEditor, modify its viewer preferences to center the
// window and hide the menu bar, and save the customized document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Microsoft.CSharp.RuntimeBinder;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string outputPath = "customized.pdf";

        // Verify the source PDF exists
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // PdfContentEditor implements IDisposable, so use a using block for deterministic cleanup
        using (PdfContentEditor editor = new PdfContentEditor())
        {
            // Load the PDF to be edited
            editor.BindPdf(sourcePath);

            // Set viewer preferences (CenterWindow and HideMenuBar) via the internal Document object.
            // PdfContentEditor does not expose these properties directly, so we use dynamic binding.
            try
            {
                dynamic doc = editor.Document; // internal Aspose.Pdf.Document instance
                var prefs = doc.ViewerPreferences; // may be null in very old versions
                prefs.CenterWindow = true;
                prefs.HideMenuBar = true;
            }
            catch (RuntimeBinderException)
            {
                // ViewerPreferences not available – log and continue with defaults.
                Console.Error.WriteLine("ViewerPreferences not supported in the current Aspose.Pdf version.");
            }

            // Save the customized PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Customized PDF saved to '{outputPath}'.");
    }
}
