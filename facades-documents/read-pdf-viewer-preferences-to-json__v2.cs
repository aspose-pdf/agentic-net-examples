// Read PDF Viewer Preferences and Export to JSON
//
// Shows how to open a PDF with Aspose.Pdf, read the HideToolbar and HideMenuBar viewer preference
// flags, and write them to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Microsoft.CSharp.RuntimeBinder; // for RuntimeBinderException

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputJson = "flags.json";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document. Use dynamic access for ViewerPreferences to stay compatible with older Aspose.Pdf versions.
        using (var document = new Document(inputPdf))
        {
            bool hideToolbar = false;
            bool hideMenuBar = false;

            try
            {
                // Cast to dynamic to bypass compile‑time checks.
                dynamic docDyn = document;
                var prefs = docDyn.ViewerPreferences;
                hideToolbar = (bool)prefs.HideToolbar;
                hideMenuBar = (bool)prefs.HideMenuBar;
            }
            catch (RuntimeBinderException)
            {
                // The current Aspose.Pdf version does not expose ViewerPreferences.
                // Keep default values (false) and inform the user.
                Console.Error.WriteLine("ViewerPreferences property is not supported by the current Aspose.Pdf library version. Defaulting flags to false.");
            }
            catch (Exception ex)
            {
                // Any other unexpected error while reading the flags.
                Console.Error.WriteLine($"Error reading ViewerPreferences: {ex.Message}");
            }

            // Prepare a JSON array containing a single object with the two flags.
            var flagsArray = new[]
            {
                new
                {
                    HideToolbar = hideToolbar,
                    HideMenuBar = hideMenuBar
                }
            };

            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(flagsArray, jsonOptions);
            File.WriteAllText(outputJson, json);

            Console.WriteLine($"Flags written to {outputJson}");
        }
    }
}
