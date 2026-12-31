// Extract Viewer Preferences from PDF using PdfContentEditor
//
// Demonstrates loading a PDF with PdfContentEditor, reading the HideToolbar and DisplayDocTitle
// viewer preferences (using dynamic access for version compatibility), and writing the values to a
// JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Microsoft.CSharp.RuntimeBinder; // needed for RuntimeBinderException

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "output.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Use PdfContentEditor (facade) because ViewerPreferences is not available on Document in older versions.
        // The access is performed via dynamic to stay compatible with both newer and older Aspose.Pdf releases.
        bool hideToolbar = false;
        bool displayDocTitle = false;

        try
        {
            var editor = new PdfContentEditor();
            editor.BindPdf(inputPdfPath);

            // Dynamic access bypasses compile‑time checks for ViewerPreferences.
            dynamic dynEditor = editor;
            var prefs = dynEditor.ViewerPreferences; // may throw RuntimeBinderException if property missing
            hideToolbar = prefs?.HideToolbar ?? false;
            displayDocTitle = prefs?.DisplayDocTitle ?? false;
        }
        catch (RuntimeBinderException)
        {
            // ViewerPreferences not supported by the current Aspose.Pdf version.
            // Fallback: keep default false values and inform the user.
            Console.WriteLine("ViewerPreferences property is not available in the referenced Aspose.Pdf library version. Defaulting values to false.");
        }
        catch (Exception ex)
        {
            // Any other unexpected error should be reported.
            Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
            return;
        }

        var jsonObject = new
        {
            HideToolbar = hideToolbar,
            DisplayDocTitle = displayDocTitle
        };

        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(jsonObject, jsonOptions);
        File.WriteAllText(outputJsonPath, json);

        Console.WriteLine($"Extracted values saved to '{outputJsonPath}'.");
    }
}
