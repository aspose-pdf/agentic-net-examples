// Export PDF Viewer Preferences to XML using PdfContentEditor
//
// Shows how to bind a PDF with PdfContentEditor, retrieve its ViewerPreferences via dynamic access,
// and write each preference as an XML element.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using System.Xml;
using System.Reflection;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Microsoft.CSharp.RuntimeBinder; // for RuntimeBinderException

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

        // Bind the PDF using PdfContentEditor (facade API)
        var editor = new PdfContentEditor();
        editor.BindPdf(inputPdf);

        // Access the underlying Document via dynamic to stay compatible with older Aspose.Pdf versions
        dynamic docDynamic = editor.Document;
        object viewerPrefs = null;
        try
        {
            // This will succeed only if the current Aspose.Pdf version exposes ViewerPreferences
            viewerPrefs = docDynamic.ViewerPreferences;
        }
        catch (RuntimeBinderException)
        {
            Console.WriteLine("ViewerPreferences property is not supported by the current Aspose.Pdf library version.");
        }

        // Prepare XML document
        var xmlDoc = new XmlDocument();
        var root = xmlDoc.CreateElement("ViewerPreferences");
        xmlDoc.AppendChild(root);

        if (viewerPrefs != null)
        {
            // Use reflection to enumerate all public instance properties of the ViewerPreferences object
            PropertyInfo[] properties = viewerPrefs.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in properties)
            {
                object value = prop.GetValue(viewerPrefs, null);
                string valueString = value != null ? value.ToString() : string.Empty;

                var prefElement = xmlDoc.CreateElement(prop.Name);
                prefElement.InnerText = valueString;
                root.AppendChild(prefElement);
            }
        }
        else
        {
            // No preferences available – create a placeholder element
            var note = xmlDoc.CreateElement("Note");
            note.InnerText = "ViewerPreferences not available in this Aspose.Pdf version.";
            root.AppendChild(note);
        }

        // Save the XML file
        xmlDoc.Save(outputXml);
        Console.WriteLine($"Viewer preferences exported to '{outputXml}'.");
    }
}
