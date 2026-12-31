// Read HideToolbar Preference from PDF and Write to Text File
//
// Demonstrates how to load a PDF with PdfContentEditor, retrieve the ViewerPreferences.HideToolbar
// flag using dynamic binding for version compatibility, and save the boolean result to a .txt file.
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
        const string txtPath = "hideToolbar.txt";

        // Verify the input PDF exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Load the PDF with PdfContentEditor (it does not implement IDisposable)
        var editor = new PdfContentEditor();
        editor.BindPdf(pdfPath);

        // Read the HideToolbar flag.
        // The ViewerPreferences property exists only in newer Aspose.Pdf versions.
        // To keep the code compilable with older versions we access it via dynamic and
        // handle the possible RuntimeBinderException gracefully.
        bool hideToolbar = false;
        try
        {
            using (var doc = new Document(pdfPath))
            {
                dynamic d = doc;               // bypass compile‑time member check
                var prefs = d.ViewerPreferences; // may throw at runtime if not present
                hideToolbar = (bool)prefs.HideToolbar;
            }
        }
        catch (RuntimeBinderException)
        {
            Console.WriteLine("ViewerPreferences property is not supported by the current Aspose.Pdf library version.");
            // hideToolbar stays at its default value (false) or you can set a different fallback.
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error while reading ViewerPreferences: {ex.Message}");
        }

        // Output the boolean value to a text file
        File.WriteAllText(txtPath, hideToolbar.ToString());

        Console.WriteLine($"HideToolbar flag: {hideToolbar}");
        Console.WriteLine($"Result written to {txtPath}");
    }
}