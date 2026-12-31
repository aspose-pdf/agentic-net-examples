// Extract PDF Viewer Preferences and Generate Report
//
// Shows how to read viewer preference settings from a PDF using Aspose.Pdf (with reflection for
// version compatibility) and create a formatted plain‑text audit report.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using System.Reflection;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string reportPath = "viewer_preferences_report.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF using the high‑level Document API.
        using (Document pdfDoc = new Document(inputPath))
        {
            // Try to obtain ViewerPreferences via reflection – the property exists only in newer
            // Aspose.Pdf versions (>= 20.9). This approach compiles against older versions as well.
            object prefsObj = pdfDoc.GetType().GetProperty("ViewerPreferences", BindingFlags.Public | BindingFlags.Instance)?.GetValue(pdfDoc);

            // Helper to read a property value safely.
            static string GetProp(object src, string propName)
            {
                if (src == null) return "N/A";
                var prop = src.GetType().GetProperty(propName, BindingFlags.Public | BindingFlags.Instance);
                if (prop == null) return "N/A";
                var val = prop.GetValue(src);
                return val?.ToString() ?? "null";
            }

            // Build a formatted plain‑text report.
            var sb = new StringBuilder();
            sb.AppendLine("PDF Viewer Preferences Report");
            sb.AppendLine($"File: {Path.GetFileName(inputPath)}");
            sb.AppendLine($"Generated: {DateTime.Now}");
            sb.AppendLine();

            if (prefsObj != null)
            {
                sb.AppendLine($"HideToolbar: {GetProp(prefsObj, "HideToolbar")} ");
                sb.AppendLine($"HideMenubar: {GetProp(prefsObj, "HideMenubar")} ");
                sb.AppendLine($"HideWindowUI: {GetProp(prefsObj, "HideWindowUI")} ");
                sb.AppendLine($"FitWindow: {GetProp(prefsObj, "FitWindow")} ");
                sb.AppendLine($"CenterWindow: {GetProp(prefsObj, "CenterWindow")} ");
                sb.AppendLine($"DisplayDocTitle: {GetProp(prefsObj, "DisplayDocTitle")} ");
                sb.AppendLine($"NonFullScreenPageMode: {GetProp(prefsObj, "NonFullScreenPageMode")} ");
                sb.AppendLine($"Direction: {GetProp(prefsObj, "Direction")} ");
                sb.AppendLine($"PrintScaling: {GetProp(prefsObj, "PrintScaling")} ");
                sb.AppendLine($"Duplex: {GetProp(prefsObj, "Duplex")} ");
                sb.AppendLine($"PickTrayByPDFSize: {GetProp(prefsObj, "PickTrayByPDFSize")} ");
            }
            else
            {
                sb.AppendLine("ViewerPreferences property is not available in the referenced Aspose.Pdf version.");
            }

            // Save the report to a text file.
            File.WriteAllText(reportPath, sb.ToString());
        }

        Console.WriteLine($"Viewer preferences report saved to '{reportPath}'.");
    }
}
