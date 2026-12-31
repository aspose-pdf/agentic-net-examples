// Extract and Serialize PDF Viewer Preferences
//
// Shows how to open a PDF with PdfContentEditor, retrieve the ViewerPreferences (using dynamic
// fallback for different Aspose.Pdf versions), and serialize the preferences to a JSON file.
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
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "viewerPrefs.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // PdfContentEditor does NOT implement IDisposable, so do NOT use a using block.
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(inputPdfPath);

        // Try to obtain ViewerPreferences via dynamic access – the property exists only in newer Aspose.Pdf versions.
        object viewerPrefs = null;
        try
        {
            dynamic dynEditor = editor;
            viewerPrefs = dynEditor.ViewerPreferences; // may throw RuntimeBinderException
        }
        catch (RuntimeBinderException)
        {
            // Fallback: some versions expose ViewerPreferences on the underlying Document object.
            try
            {
                dynamic dynDoc = editor.Document;
                viewerPrefs = dynDoc?.ViewerPreferences;
            }
            catch (RuntimeBinderException) { /* ignore */ }
        }

        if (viewerPrefs == null)
        {
            Console.WriteLine("ViewerPreferences property is not supported by the current Aspose.Pdf library version.");
            return;
        }

        // Serialize the ViewerPreferences object to a JSON file (binary formatter is obsolete).
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(viewerPrefs, jsonOptions);
        File.WriteAllText(outputJsonPath, json);

        Console.WriteLine($"Viewer preferences have been saved to '{outputJsonPath}'.");
    }
}
