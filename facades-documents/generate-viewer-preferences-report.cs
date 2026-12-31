// Generate Viewer Preferences Report from PDF
//
// Opens a PDF with Aspose.Pdf, reads its ViewerPreferences (if supported), and writes a formatted
// plain‑text summary report.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Microsoft.CSharp.RuntimeBinder; // for RuntimeBinderException

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string reportTxt = "viewer_preferences_report.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF. Document implements IDisposable, so we use a using block.
        using (Document pdfDoc = new Document(inputPdf))
        {
            // ViewerPreferences was added in later Aspose.Pdf releases. To keep the code
            // compatible with older versions we access it via dynamic and handle the case
            // where the property does not exist at runtime.
            dynamic doc = pdfDoc;
            object prefsObj = null;
            try
            {
                prefsObj = doc.ViewerPreferences; // will succeed only on newer libraries
            }
            catch (RuntimeBinderException)
            {
                // Property not available – we will generate a report indicating the lack of support.
            }

            // Build a plain‑text report
            var sb = new StringBuilder();
            sb.AppendLine("Viewer Preferences Report");
            sb.AppendLine($"Source PDF: {Path.GetFileName(inputPdf)}");
            sb.AppendLine(new string('=', 30));

            if (prefsObj != null)
            {
                // The object is of type Aspose.Pdf.ViewerPreferences. We can use dynamic again
                // to read its members without a compile‑time dependency on the exact type.
                dynamic prefs = prefsObj;
                sb.AppendLine($"HideToolbar          : {prefs.HideToolbar}");
                sb.AppendLine($"HideMenubar          : {prefs.HideMenubar}");
                sb.AppendLine($"HideWindowUI         : {prefs.HideWindowUI}");
                sb.AppendLine($"FitWindow            : {prefs.FitWindow}");
                sb.AppendLine($"CenterWindow         : {prefs.CenterWindow}");
                sb.AppendLine($"DisplayDocTitle      : {prefs.DisplayDocTitle}");
                sb.AppendLine($"NonFullScreenPageMode: {prefs.NonFullScreenPageMode}");
                sb.AppendLine($"Direction            : {prefs.Direction}");
                sb.AppendLine($"PrintScaling         : {prefs.PrintScaling}");
                sb.AppendLine($"Duplex               : {prefs.Duplex}");
                sb.AppendLine($"PickTrayByPDFSize    : {prefs.PickTrayByPDFSize}");
                sb.AppendLine($"PrintPageRange       : {prefs.PrintPageRange}");
                sb.AppendLine($"PrintPageMode        : {prefs.PrintPageMode}");
            }
            else
            {
                sb.AppendLine("ViewerPreferences property is not available in the referenced Aspose.Pdf version.");
                sb.AppendLine("Upgrade the Aspose.Pdf NuGet package to a version that includes ViewerPreferences (e.g., 20.9 or later) to obtain detailed preferences.");
            }

            // Write report to file
            File.WriteAllText(reportTxt, sb.ToString());
        }

        Console.WriteLine($"Viewer preferences report written to '{reportTxt}'.");
    }
}
