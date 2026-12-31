// Extract PDF Viewer Preferences and Save to XML
//
// Shows how to read the ViewerPreferences (CenterWindow, HideMenuBar, HideToolbar) from a PDF using
// PdfContentEditor and write the values to an XML file, with fallback for older Aspose.Pdf
// versions.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using System.Xml.Linq;
using Microsoft.CSharp.RuntimeBinder; // needed for RuntimeBinderException (optional, but explicit)

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputXml = "viewer_preferences.xml";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF with PdfContentEditor
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(inputPdf);

        // The ViewerPreferences property exists only in newer Aspose.Pdf versions.
        // To keep the code compatible with older versions we access it via dynamic and
        // handle the possible RuntimeBinderException gracefully.
        bool centerWindow = false;
        bool hideMenuBar = false;
        bool hideToolbar = false;
        bool prefsAvailable = false;

        try
        {
            dynamic doc = editor.Document; // use dynamic to bypass compile‑time checks
            var prefs = doc.ViewerPreferences; // may throw RuntimeBinderException if the member does not exist
            centerWindow = prefs.CenterWindow;
            hideMenuBar = prefs.HideMenuBar;
            hideToolbar = prefs.HideToolbar;
            prefsAvailable = true;
        }
        catch (RuntimeBinderException)
        {
            Console.WriteLine("ViewerPreferences property is not supported by the current Aspose.Pdf library version. Default values will be used.");
        }
        catch (Exception ex)
        {
            // Any other unexpected exception should be reported.
            Console.WriteLine($"Unexpected error while reading viewer preferences: {ex.Message}");
        }

        // Build the XML document with the required values (use defaults if the property is unavailable)
        XDocument xml = new XDocument(
            new XElement("ViewerPreferences",
                new XElement("CenterWindow", centerWindow),
                new XElement("HideMenuBar", hideMenuBar),
                new XElement("HideToolbar", hideToolbar)
            )
        );

        // Save the XML file
        xml.Save(outputXml);
        Console.WriteLine($"Viewer preferences {(prefsAvailable ? "extracted" : "defaulted")} and saved to '{outputXml}'.");
    }
}
