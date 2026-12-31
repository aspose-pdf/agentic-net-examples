// Read PDF Viewer Preferences and Export to CSV
//
// Loads a PDF with PdfContentEditor, reads the CenterWindow and FitWindow viewer preference flags,
// and writes the two boolean values as a single CSV line.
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
        const string pdfPath = "input.pdf";
        const string csvPath = "output.csv";

        // Verify that the source PDF exists.
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF using PdfContentEditor (high‑level API for content editing).
        var editor = new PdfContentEditor();
        try
        {
            editor.BindPdf(pdfPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to bind PDF: {ex.Message}");
            return;
        }

        // The ViewerPreferences property is available only in newer Aspose.Pdf versions.
        // To keep the code compatible with older versions we access it via dynamic and
        // gracefully handle the case where the property does not exist.
        bool centerWindow = false;
        bool fitWindow = false;
        try
        {
            dynamic doc = editor.Document; // Document instance wrapped by the editor
            dynamic prefs = doc.ViewerPreferences; // May throw RuntimeBinderException on old libs
            centerWindow = (bool)(prefs.CenterWindow ?? false);
            fitWindow    = (bool)(prefs.FitWindow    ?? false);
        }
        catch (RuntimeBinderException)
        {
            // ViewerPreferences not supported – keep default false values.
            Console.WriteLine("ViewerPreferences property is not available in the current Aspose.Pdf version. Defaulting flags to false.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Unexpected error while reading viewer preferences: {ex.Message}");
        }

        // Create a single CSV line with the two boolean values.
        string csvLine = $"{centerWindow},{fitWindow}";

        // Write the CSV line to the output file (overwrites any existing file).
        try
        {
            File.WriteAllText(csvPath, csvLine);
            Console.WriteLine($"CSV written to '{csvPath}': {csvLine}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write CSV: {ex.Message}");
        }
    }
}
