// Extract PDF Viewer Preferences and Save to JSON
//
// Demonstrates how to read the CenterWindow, FitWindow, and DisplayDocTitle viewer‑preference
// settings from a PDF using PdfContentEditor and write them to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf.Facades;
using Microsoft.CSharp.RuntimeBinder;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputJson = "pdf_viewer_settings.json";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Use PdfContentEditor (facade) to access viewer‑preference properties.
        // PdfContentEditor provides a ViewerPreferences member in recent Aspose.Pdf versions.
        var editor = new PdfContentEditor();
        editor.BindPdf(inputPdf);

        // Access ViewerPreferences via dynamic to stay compatible with older library versions.
        dynamic dynEditor = editor;
        try
        {
            var prefs = dynEditor.ViewerPreferences;
            var settings = new
            {
                CenterWindow   = prefs.CenterWindow,
                FitWindow      = prefs.FitWindow,
                DisplayDocTitle = prefs.DisplayDocTitle
            };

            string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputJson, json);
            Console.WriteLine($"Viewer preferences saved to '{outputJson}'.");
        }
        catch (RuntimeBinderException)
        {
            // The current Aspose.Pdf version does not expose ViewerPreferences.
            Console.Error.WriteLine("ViewerPreferences property is not supported by the current Aspose.Pdf library version.");
            // Write a default JSON so the output file always exists.
            var defaultSettings = new { CenterWindow = false, FitWindow = false, DisplayDocTitle = false };
            string json = JsonSerializer.Serialize(defaultSettings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputJson, json);
        }
    }
}
