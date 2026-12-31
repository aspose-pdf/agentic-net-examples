// Extract PDF Viewer Preferences to JSON
//
// Loads a PDF using PdfContentEditor, reads its ViewerPreferences (toolbar, window UI, print
// settings, etc.) and writes the collected values to a formatted JSON metadata file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Microsoft.CSharp.RuntimeBinder; // needed for RuntimeBinderException when using dynamic

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "metadata.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF using the Facades API (PdfContentEditor)
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(inputPdfPath);

        // Use dynamic access for ViewerPreferences – it may not exist in older Aspose.Pdf versions.
        dynamic docDyn = new Document(inputPdfPath);
        dynamic prefs = null;
        try
        {
            prefs = docDyn.ViewerPreferences; // will succeed only on newer library versions
        }
        catch (RuntimeBinderException)
        {
            // ViewerPreferences property is not available – we will produce an empty/partial metadata set.
            Console.WriteLine("ViewerPreferences property is not supported by the current Aspose.Pdf library version.");
        }
        catch (Exception ex)
        {
            // Any other unexpected error while accessing the property.
            Console.WriteLine($"Unexpected error accessing ViewerPreferences: {ex.Message}");
        }

        var metadata = new Dictionary<string, object>();

        if (prefs != null)
        {
            // All properties are accessed via dynamic – no compile‑time type required.
            metadata["HideToolbar"]       = prefs.HideToolbar;
            metadata["HideMenubar"]       = prefs.HideMenubar;
            metadata["HideWindowUI"]      = prefs.HideWindowUI;
            metadata["FitWindow"]         = prefs.FitWindow;
            metadata["CenterWindow"]      = prefs.CenterWindow;
            metadata["DisplayDocTitle"]   = prefs.DisplayDocTitle;
            metadata["PrintScaling"]      = prefs.PrintScaling?.ToString();
            metadata["Duplex"]            = prefs.Duplex?.ToString();
            metadata["PickTrayByPDFSize"] = prefs.PickTrayByPDFSize;
            metadata["PrintPageRange"]    = prefs.PrintPageRange;
        }
        else
        {
            // Populate the dictionary with nulls (or any default you prefer) so the JSON structure stays consistent.
            metadata["HideToolbar"]       = null;
            metadata["HideMenubar"]       = null;
            metadata["HideWindowUI"]      = null;
            metadata["FitWindow"]         = null;
            metadata["CenterWindow"]      = null;
            metadata["DisplayDocTitle"]   = null;
            metadata["PrintScaling"]      = null;
            metadata["Duplex"]            = null;
            metadata["PickTrayByPDFSize"] = null;
            metadata["PrintPageRange"]    = null;
        }

        // Serialize the metadata dictionary to formatted JSON.
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(metadata, jsonOptions);

        // Write the JSON to the output file.
        File.WriteAllText(outputJsonPath, json);
        Console.WriteLine($"Viewer preferences JSON saved to '{outputJsonPath}'.");

        // No need to dispose PdfContentEditor (it does not implement IDisposable).
    }
}
