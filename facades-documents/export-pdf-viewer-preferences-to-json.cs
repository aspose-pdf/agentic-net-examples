// Export PDF Viewer Preferences (HideMenuBar, HideToolbar) to JSON
//
// Shows how to open a PDF with PdfContentEditor, read the HideMenuBar and HideToolbar viewer
// preferences, and write them to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Microsoft.CSharp.RuntimeBinder; // Required for RuntimeBinderException when using dynamic

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputJson = "viewerPreferences.json";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF using PdfContentEditor (facade API)
        using (PdfContentEditor editor = new PdfContentEditor())
        {
            editor.BindPdf(inputPdf);

            // Access the underlying Document via dynamic to stay compatible with older Aspose.Pdf versions
            dynamic docDyn = editor.Document;
            bool hideMenuBar = false;
            bool hideToolbar = false;

            try
            {
                var prefs = docDyn.ViewerPreferences; // May not exist in older versions
                hideMenuBar = (bool)prefs.HideMenuBar;
                hideToolbar = (bool)prefs.HideToolbar;
            }
            catch (RuntimeBinderException)
            {
                Console.WriteLine("ViewerPreferences property is not supported by the current Aspose.Pdf library version. Defaulting to false.");
            }
            catch (Exception ex)
            {
                // Any other unexpected exception should be reported but not crash the program
                Console.WriteLine($"Unexpected error while reading viewer preferences: {ex.Message}");
            }

            // Prepare a JSON array with the two preferences
            var preferencesArray = new[]
            {
                new { HideMenuBar = hideMenuBar, HideToolbar = hideToolbar }
            };

            string json = JsonSerializer.Serialize(preferencesArray, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON to the output file
            File.WriteAllText(outputJson, json);

            Console.WriteLine($"Viewer preferences exported to '{outputJson}'.");
        }
    }
}
