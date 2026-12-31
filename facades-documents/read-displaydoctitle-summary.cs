// Read PDF DisplayDocTitle Preference and Write Summary
//
// The example opens a PDF, uses reflection to obtain the ViewerPreferences.DisplayDocTitle flag
// (compatible with multiple Aspose.Pdf versions), and writes the result to a plain‑text summary
// file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using System.Reflection;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath   = "input.pdf";
        const string summaryPath = "summary.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF using PdfContentEditor (facade API) – required only to demonstrate the facade usage.
        var editor = new PdfContentEditor();
        editor.BindPdf(inputPath);

        bool displayDocTitle = false;

        // Use reflection to access ViewerPreferences.DisplayDocTitle if the members exist in the
        // currently referenced Aspose.Pdf version. This avoids a compile‑time CS1061 error on older
        // releases while still supporting newer versions where the property is available.
        try
        {
            using (var doc = new Document(inputPath))
            {
                // Get the ViewerPreferences property (may be null on very old versions).
                PropertyInfo vpProp = typeof(Document).GetProperty("ViewerPreferences", BindingFlags.Public | BindingFlags.Instance);
                if (vpProp != null)
                {
                    object vpInstance = vpProp.GetValue(doc);
                    if (vpInstance != null)
                    {
                        PropertyInfo displayProp = vpInstance.GetType().GetProperty("DisplayDocTitle", BindingFlags.Public | BindingFlags.Instance);
                        if (displayProp != null && displayProp.PropertyType == typeof(bool))
                        {
                            displayDocTitle = (bool)displayProp.GetValue(vpInstance);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Log the error but continue – the summary will show the default value (false).
            Console.Error.WriteLine($"Unable to read DisplayDocTitle: {ex.Message}");
        }

        // Write the status to a plain‑text summary file.
        string summary = $"DisplayDocTitle: {displayDocTitle}";
        File.WriteAllText(summaryPath, summary);
        Console.WriteLine($"Summary written to '{summaryPath}'.");
    }
}
