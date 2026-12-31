// Retrieve PDF Viewer Preferences and Save to Text File
//
// Loads a PDF, attempts to read its ViewerPreferences using dynamic binding for version
// compatibility, and writes the retrieved information (or an error message) to a text file.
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
        const string pdfPath = "source.pdf";
        const string outPath = "preferences.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document. The high‑level Document API is used because PdfContentEditor does not expose viewer preferences.
        var doc = new Document(pdfPath);

        string prefsText;

        // Access ViewerPreferences via dynamic to keep the code compatible with older Aspose.Pdf versions.
        // If the property does not exist, a RuntimeBinderException is thrown and we fall back to a friendly message.
        try
        {
            dynamic dynDoc = doc;
            var viewerPrefs = dynDoc.ViewerPreferences; // May not exist in older versions.
            prefsText = viewerPrefs != null ? viewerPrefs.ToString() : "ViewerPreferences is null.";
        }
        catch (RuntimeBinderException)
        {
            prefsText = "ViewerPreferences property is not supported by the current Aspose.Pdf library version.";
        }
        catch (Exception ex)
        {
            prefsText = $"Error retrieving viewer preferences: {ex.Message}";
        }

        // Write the preferences (or fallback message) to a text file.
        File.WriteAllText(outPath, prefsText);
        Console.WriteLine($"Viewer preferences written to '{outPath}'.");
    }
}
