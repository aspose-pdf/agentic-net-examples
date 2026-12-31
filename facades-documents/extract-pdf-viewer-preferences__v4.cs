// Export PDF Viewer Preferences to Separate Text Files
//
// Opens a PDF with Aspose.Pdf, retrieves all ViewerPreferences settings via dynamic access and
// reflection, and saves each setting into its own .txt file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Microsoft.CSharp.RuntimeBinder; // for RuntimeBinderException (optional, but helps clarity)

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputDir = "ViewerPreferences";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Load the PDF document. Use dynamic to access ViewerPreferences only if the runtime library supports it.
        Document pdfDoc = new Document(inputPath);
        dynamic doc = pdfDoc; // cast to dynamic to bypass compile‑time checks
        object prefsObj = null;
        try
        {
            prefsObj = doc.ViewerPreferences; // may throw RuntimeBinderException on older Aspose.Pdf versions
        }
        catch (RuntimeBinderException)
        {
            Console.WriteLine("ViewerPreferences property is not available in the referenced Aspose.Pdf version.");
            return; // nothing to export
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error while accessing ViewerPreferences: {ex.Message}");
            return;
        }

        // At this point prefsObj is a ViewerPreferences instance. Use reflection to read its public properties.
        var prefsType = prefsObj.GetType();
        var properties = prefsType.GetProperties();
        foreach (var prop in properties)
        {
            try
            {
                var value = prop.GetValue(prefsObj, null);
                string fileName = $"{prop.Name}.txt";
                WritePreference(Path.Combine(outputDir, fileName), value);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to read property '{prop.Name}': {ex.Message}");
            }
        }

        Console.WriteLine("Viewer preferences have been saved to individual text files.");
    }

    // Helper method to write a single preference value to a file
    static void WritePreference(string filePath, object value)
    {
        try
        {
            File.WriteAllText(filePath, value?.ToString() ?? string.Empty);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write '{filePath}': {ex.Message}");
        }
    }
}
