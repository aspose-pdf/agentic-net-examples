// Export PDF Viewer Preferences to CSV
//
// Loads a PDF with Aspose.Pdf, accesses the ViewerPreferences object, enumerates its boolean
// properties via reflection, and writes the property names and values to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "viewer_preferences.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF using the high‑level Document API (available in all Aspose.Pdf versions)
        Document pdfDoc = new Document(inputPdfPath);

        // Try to obtain the ViewerPreferences object. The property exists only in newer versions,
        // so we use dynamic access wrapped in a try‑catch to keep the code compatible with older releases.
        object preferencesObj;
        try
        {
            // "dynamic" bypasses compile‑time checking; if the property does not exist a RuntimeBinderException is thrown.
            dynamic dynDoc = pdfDoc;
            preferencesObj = dynDoc.ViewerPreferences;
        }
        catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
        {
            Console.Error.WriteLine("ViewerPreferences property is not supported by the current Aspose.Pdf library version.");
            return;
        }

        // Use reflection on the actual ViewerPreferences type to enumerate boolean properties.
        Type prefsType = preferencesObj.GetType();
        var boolProperties = prefsType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                      .Where(p => p.PropertyType == typeof(bool));

        // Write property name and value to CSV.
        using (StreamWriter writer = new StreamWriter(outputCsvPath, false, Encoding.UTF8))
        {
            foreach (PropertyInfo prop in boolProperties)
            {
                bool value = (bool)prop.GetValue(preferencesObj);
                writer.WriteLine($"{prop.Name},{value}");
            }
        }

        Console.WriteLine($"Viewer preferences exported to '{outputCsvPath}'.");
    }
}
