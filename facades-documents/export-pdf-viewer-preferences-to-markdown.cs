// Export PDF Viewer Preferences to Markdown
//
// Loads a PDF with Aspose.Pdf, obtains its ViewerPreferences via reflection, and writes each
// preference name and value to a markdown file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using System.Reflection;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputMdPath = "viewer_preferences.md";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // Load the PDF using the high‑level Document API (ViewerPreferences is a member of Document)
        Document pdfDoc = new Document(inputPdfPath);

        // Try to obtain the ViewerPreferences object via reflection – it may not exist in older library versions
        PropertyInfo viewerPrefProp = typeof(Document).GetProperty("ViewerPreferences", BindingFlags.Public | BindingFlags.Instance);
        if (viewerPrefProp == null)
        {
            Console.Error.WriteLine("ViewerPreferences property is not available in the referenced Aspose.Pdf version.");
            return;
        }

        object prefsObj = viewerPrefProp.GetValue(pdfDoc);
        if (prefsObj == null)
        {
            Console.Error.WriteLine("ViewerPreferences object could not be retrieved.");
            return;
        }

        Type prefsType = prefsObj.GetType();
        PropertyInfo[] properties = prefsType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        using (StreamWriter writer = new StreamWriter(outputMdPath, false))
        {
            writer.WriteLine("# PDF Viewer Preferences");
            writer.WriteLine();

            foreach (PropertyInfo prop in properties)
            {
                object value = prop.GetValue(prefsObj, null);
                string displayValue = value?.ToString() ?? "null";
                writer.WriteLine($"- **{prop.Name}**: {displayValue}");
            }
        }

        Console.WriteLine($"Viewer preferences exported to '{outputMdPath}'.");
    }
}
