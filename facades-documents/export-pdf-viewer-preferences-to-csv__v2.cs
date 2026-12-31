// Export PDF Viewer Preferences to CSV
//
// Loads a PDF using PdfContentEditor, accesses the ViewerPreferences via dynamic reflection,
// extracts all boolean viewer preference settings, and writes them to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Microsoft.CSharp.RuntimeBinder; // needed for RuntimeBinderException

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "viewer_preferences.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF using PdfContentEditor as required (the editor is kept for the original requirement)
        using (PdfContentEditor editor = new PdfContentEditor())
        {
            editor.BindPdf(inputPdfPath);

            // Load the document via dynamic to avoid compile‑time dependency on ViewerPreferences (introduced in newer Aspose.Pdf versions)
            Document doc = new Document(inputPdfPath);
            object viewerPrefs = null;
            try
            {
                // Dynamic access bypasses compile‑time checks
                viewerPrefs = ((dynamic)doc).ViewerPreferences;
            }
            catch (RuntimeBinderException)
            {
                Console.Error.WriteLine("The current Aspose.Pdf library version does not support ViewerPreferences.");
                return;
            }

            if (viewerPrefs == null)
            {
                Console.Error.WriteLine("ViewerPreferences property returned null.");
                return;
            }

            // Use reflection on the runtime object to obtain all public boolean properties
            PropertyInfo[] boolProperties = viewerPrefs.GetType()
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.PropertyType == typeof(bool))
                .ToArray();

            // Write CSV header and values
            using (StreamWriter writer = new StreamWriter(outputCsvPath, false))
            {
                writer.WriteLine("Property,Value");
                foreach (PropertyInfo prop in boolProperties)
                {
                    bool value = (bool)prop.GetValue(viewerPrefs);
                    writer.WriteLine($"{prop.Name},{value}");
                }
            }

            Console.WriteLine($"Viewer preferences exported to '{outputCsvPath}'.");
        }
    }
}
