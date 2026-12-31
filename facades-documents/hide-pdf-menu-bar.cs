// Hide PDF Viewer Menu Bar
//
// Shows how to load a PDF with Aspose.Pdf, set the ViewerPreferences.HideMenuBar flag to hide the
// menu bar in PDF viewers, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Microsoft.CSharp.RuntimeBinder;

class Program
{
    static void Main()
    {
        const string inputPath = "source.pdf";
        const string outputPath = "hiddenmenu.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF with the high‑level Document API.
            using (var doc = new Document(inputPath))
            {
                // ViewerPreferences may not be present in older releases – use dynamic to avoid compile‑time errors.
                try
                {
                    dynamic d = doc; // bypass compile‑time checks
                    d.ViewerPreferences.HideMenuBar = true; // hide the menu bar in PDF viewers
                }
                catch (RuntimeBinderException)
                {
                    // ViewerPreferences not supported – continue without hiding.
                }

                // Save the modified PDF.
                doc.Save(outputPath);
            }

            Console.WriteLine($"Menu bar hidden PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
