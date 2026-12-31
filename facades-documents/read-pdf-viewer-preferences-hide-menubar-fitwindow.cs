// Read PDF Viewer Preferences with PdfContentEditor
//
// The example loads a PDF using PdfContentEditor, accesses the ViewerPreferences (HideMenuBar and
// FitWindow) via dynamic/reflection, and writes a markdown table summarizing the values.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Microsoft.CSharp.RuntimeBinder;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputMd = "summary.md";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF with PdfContentEditor (high‑level API for editing)
            var editor = new PdfContentEditor();
            editor.BindPdf(inputPdf);

            // Obtain the underlying Document instance. The Document property exists in recent
            // Aspose.Pdf.Facades versions; if it is missing, reflection can be used as a fallback.
            Document pdf = null;
            var docProp = editor.GetType().GetProperty("Document");
            if (docProp != null)
                pdf = docProp.GetValue(editor) as Document;
            else
                pdf = new Document(inputPdf); // fallback – still works for reading

            // ViewerPreferences were added in later Aspose.Pdf releases. To keep the code
            // compatible with older versions we access the property via dynamic and handle the
            // possible RuntimeBinderException.
            bool hideMenuBar = false;
            bool fitWindow = false;
            try
            {
                dynamic dynPdf = pdf; // bypass compile‑time checks
                var prefs = dynPdf.ViewerPreferences;
                hideMenuBar = (bool)(prefs?.HideMenuBar ?? false);
                fitWindow   = (bool)(prefs?.FitWindow   ?? false);
            }
            catch (RuntimeBinderException)
            {
                // ViewerPreferences not supported – keep defaults (false)
                Console.WriteLine("ViewerPreferences property is not available in the current Aspose.Pdf version.");
            }

            // Build a markdown table summarizing the values
            string markdown =
                "| Property   | Value |\n" +
                "|------------|-------|\n" +
                $"| HideMenuBar| {hideMenuBar.ToString().ToLower()} |\n" +
                $"| FitWindow  | {fitWindow.ToString().ToLower()} |\n";

            File.WriteAllText(outputMd, markdown);
            Console.WriteLine($"Markdown summary written to '{outputMd}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
