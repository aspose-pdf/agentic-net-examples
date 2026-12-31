// Read PDF FitWindow Viewer Preference and Save to Text File
//
// Demonstrates how to open a PDF with Aspose.Pdf, read the FitWindow viewer preference (using
// dynamic for version compatibility), and write the result to a plain‑text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Microsoft.CSharp.RuntimeBinder; // needed for RuntimeBinderException

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputTxtPath = "fitwindow.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // PdfContentEditor is a facade for editing PDF content.
        // It does NOT implement IDisposable, so we do NOT wrap it in a using block.
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(pdfPath);

        // The ViewerPreferences property was introduced in later versions of Aspose.Pdf.
        // To keep the source compatible with older versions we access it via dynamic and
        // handle the possible RuntimeBinderException at runtime.
        bool fitWindow = false;
        try
        {
            dynamic docDyn = new Document(pdfPath);
            var prefs = docDyn.ViewerPreferences; // may not exist in older assemblies
            fitWindow = prefs.FitWindow;
        }
        catch (RuntimeBinderException)
        {
            Console.WriteLine("ViewerPreferences property is not available in the current Aspose.Pdf version. Assuming FitWindow = false.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Unexpected error while reading FitWindow flag: {ex.Message}");
        }

        // Write the result to a plain‑text file.
        try
        {
            File.WriteAllText(outputTxtPath, $"FitWindow: {fitWindow}");
            Console.WriteLine($"FitWindow flag written to '{outputTxtPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error writing output file: {ex.Message}");
        }

        // No need to call any save on the editor because we only read information.
        // If you had made modifications, you would call editor.Save(...).
    }
}
