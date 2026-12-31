// Generate HTML Report of PDF Viewer Preferences
//
// Loads a PDF using PdfContentEditor, accesses its ViewerPreferences (with dynamic fallback for
// older Aspose.Pdf versions), and creates an HTML page that lists all viewer preference settings.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Microsoft.CSharp.RuntimeBinder;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputHtml = "viewer_preferences.html";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // PdfContentEditor does NOT implement IDisposable – do NOT wrap in using.
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(inputPdf);

        // The underlying Document is IDisposable – wrap it in using.
        using (Document doc = editor.Document)
        {
            // ViewerPreferences was added in later Aspose.Pdf versions. Use dynamic access
            // so the code compiles against older versions as well.
            dynamic vp = null;
            bool hasViewerPreferences = false;
            try
            {
                vp = ((dynamic)doc).ViewerPreferences;
                hasViewerPreferences = true;
            }
            catch (RuntimeBinderException)
            {
                Console.WriteLine("ViewerPreferences property is not available in the current Aspose.Pdf library version.");
            }

            if (!hasViewerPreferences)
            {
                // Generate a minimal HTML indicating the lack of viewer preferences.
                var minimalHtml = new StringBuilder();
                minimalHtml.AppendLine("<!DOCTYPE html>");
                minimalHtml.AppendLine("<html lang=\"en\"><head><meta charset=\"UTF-8\"><title>PDF Viewer Preferences</title></head><body>");
                minimalHtml.AppendLine("<h2 style=\"text-align:center;\">Viewer Preferences not supported</h2>");
                minimalHtml.AppendLine("</body></html>");
                File.WriteAllText(outputHtml, minimalHtml.ToString(), Encoding.UTF8);
                Console.WriteLine($"Viewer preferences HTML saved to '{outputHtml}'.");
                return;
            }

            // Build HTML using the dynamic viewer preferences object.
            StringBuilder html = new StringBuilder();
            html.AppendLine("<!DOCTYPE html>");
            html.AppendLine("<html lang=\"en\">");
            html.AppendLine("<head>");
            html.AppendLine("  <meta charset=\"UTF-8\">");
            html.AppendLine("  <title>PDF Viewer Preferences</title>");
            html.AppendLine("  <style>");
            html.AppendLine("    table { border-collapse: collapse; width: 80%; margin: 20px auto; }");
            html.AppendLine("    th, td { border: 1px solid #ccc; padding: 8px; text-align: left; }");
            html.AppendLine("    th { background-color: #f2f2f2; }");
            html.AppendLine("  </style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");
            html.AppendLine("  <h2 style=\"text-align:center;\">PDF Viewer Preferences</h2>");
            html.AppendLine("  <table>");
            html.AppendLine("    <tr><th>Preference</th><th>Value</th></tr>");

            // Boolean preferences
            html.AppendLine($"    <tr><td>HideToolbar</td><td>{vp.HideToolbar}</td></tr>");
            html.AppendLine($"    <tr><td>HideMenubar</td><td>{vp.HideMenubar}</td></tr>");
            html.AppendLine($"    <tr><td>HideWindowUI</td><td>{vp.HideWindowUI}</td></tr>");
            html.AppendLine($"    <tr><td>FitWindow</td><td>{vp.FitWindow}</td></tr>");
            html.AppendLine($"    <tr><td>CenterWindow</td><td>{vp.CenterWindow}</td></tr>");
            html.AppendLine($"    <tr><td>DisplayDocTitle</td><td>{vp.DisplayDocTitle}</td></tr>");
            html.AppendLine($"    <tr><td>NonFullScreenPageMode</td><td>{vp.NonFullScreenPageMode}</td></tr>");
            html.AppendLine($"    <tr><td>PickTrayByPDFSize</td><td>{vp.PickTrayByPDFSize}</td></tr>");
            html.AppendLine($"    <tr><td>PrintPageRange</td><td>{vp.PrintPageRange}</td></tr>");

            // Enum preferences
            html.AppendLine($"    <tr><td>Direction</td><td>{vp.Direction}</td></tr>");
            html.AppendLine($"    <tr><td>PrintScaling</td><td>{vp.PrintScaling}</td></tr>");
            html.AppendLine($"    <tr><td>Duplex</td><td>{vp.Duplex}</td></tr>");

            // Numeric range preferences (if enabled)
            if (vp.PrintPageRange)
            {
                html.AppendLine($"    <tr><td>PrintPageRangeFrom</td><td>{vp.PrintPageRangeFrom}</td></tr>");
                html.AppendLine($"    <tr><td>PrintPageRangeTo</td><td>{vp.PrintPageRangeTo}</td></tr>");
            }

            html.AppendLine("  </table>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");

            File.WriteAllText(outputHtml, html.ToString(), Encoding.UTF8);
            Console.WriteLine($"Viewer preferences HTML saved to '{outputHtml}'.");
        }
    }
}
