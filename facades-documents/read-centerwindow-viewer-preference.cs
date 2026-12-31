// Read CenterWindow Viewer Preference from PDF and Save to Text
//
// Demonstrates loading a PDF with PdfContentEditor, retrieving the CenterWindow viewer preference,
// and writing the boolean value to a text file.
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
        const string outputTxtPath = "centerWindow.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Load the PDF using PdfContentEditor as required.
            var editor = new PdfContentEditor();
            editor.BindPdf(pdfPath);

            // Access ViewerPreferences via dynamic to stay compatible with older Aspose.Pdf versions.
            bool centerWindow = false;
            try
            {
                dynamic doc = editor.Document; // Document instance inside the editor
                var prefs = doc.ViewerPreferences; // May not exist in older versions
                centerWindow = prefs?.CenterWindow ?? false;
            }
            catch (RuntimeBinderException)
            {
                // ViewerPreferences (or CenterWindow) is not supported by the current library version.
                Console.WriteLine("ViewerPreferences property is not available in this Aspose.Pdf version. Assuming CenterWindow = false.");
            }

            // Write the flag value to a text file.
            File.WriteAllText(outputTxtPath, centerWindow.ToString());
            Console.WriteLine($"CenterWindow flag ({centerWindow}) written to '{outputTxtPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
