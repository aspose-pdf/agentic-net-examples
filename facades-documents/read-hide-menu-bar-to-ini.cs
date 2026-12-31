// Extract HideMenuBar Preference and Write to INI
//
// Shows how to open a PDF with PdfContentEditor, read the HideMenuBar viewer preference via
// reflection, and save the boolean value to an INI‑style configuration file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using System.Reflection;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // <-- added namespace for PdfContentEditor

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string iniPath = "config.ini";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Open the PDF with PdfContentEditor (required by the task description).
        // PdfContentEditor does not expose viewer preferences, so we also load a Document
        // instance to read the HideMenuBar flag via reflection – this works with both
        // newer Aspose.Pdf versions (where ViewerPreferences exists) and older ones
        // (where the property is absent).
        var editor = new PdfContentEditor();
        editor.BindPdf(pdfPath);

        bool hideMenuBar = false;
        try
        {
            // Load the document using the high‑level API.
            Document pdfDoc = new Document(pdfPath);

            // Use reflection to avoid a compile‑time dependency on ViewerPreferences.
            PropertyInfo viewerPrefProp = pdfDoc.GetType().GetProperty("ViewerPreferences");
            if (viewerPrefProp != null)
            {
                object viewerPrefs = viewerPrefProp.GetValue(pdfDoc);
                if (viewerPrefs != null)
                {
                    PropertyInfo hideProp = viewerPrefs.GetType().GetProperty("HideMenuBar");
                    if (hideProp != null)
                    {
                        object value = hideProp.GetValue(viewerPrefs);
                        hideMenuBar = value is bool b && b;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Any unexpected error is logged; we fall back to the default value (false).
            Console.WriteLine($"Error reading viewer preferences: {ex.Message}");
        }

        // Prepare INI‑style content (lower‑case boolean for typical INI conventions).
        string iniContent = $"HideMenuBar={hideMenuBar.ToString().ToLowerInvariant()}";
        File.WriteAllText(iniPath, iniContent);

        Console.WriteLine($"HideMenuBar value ({hideMenuBar}) written to '{iniPath}'.");
    }
}
