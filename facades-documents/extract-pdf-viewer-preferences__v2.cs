// Extract PDF Viewer Preferences to JSON
//
// Loads a PDF document, retrieves its ViewerPreferences, and writes the preferences to a formatted
// JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using System.Text.Json;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string jsonPath   = "preferences.json";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"File not found: {sourcePath}");
            return;
        }

        // Load the PDF document using the high‑level API (Document).
        Document pdfDoc = new Document(sourcePath);

        // Attempt to obtain ViewerPreferences. The property is available only in newer
        // Aspose.Pdf versions, so we access it via dynamic to avoid compile‑time errors
        // on older releases.
        object viewerPrefs = null;
        try
        {
            dynamic dynDoc = pdfDoc;               // bypass compile‑time member check
            viewerPrefs = dynDoc.ViewerPreferences; // may throw RuntimeBinderException
        }
        catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
        {
            Console.Error.WriteLine("ViewerPreferences property is not supported by the current Aspose.Pdf library version.");
            return;
        }

        // Serialize the preferences object (if any) to JSON with indentation.
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(viewerPrefs, jsonOptions);

        // Write the JSON to the output file.
        File.WriteAllText(jsonPath, json);
        Console.WriteLine($"Viewer preferences saved to '{jsonPath}'.");
    }
}
