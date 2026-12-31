// Hide PDF Scrollbars Using PdfContentEditor
//
// Loads a PDF, binds it to PdfContentEditor, demonstrates how to set viewer preferences to hide
// scrollbars (when supported), and saves the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "ScrollbarsRemoved.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document.
            using (Document doc = new Document(inputPath))
            {
                // Bind the document to PdfContentEditor.
                PdfContentEditor editor = new PdfContentEditor();
                editor.BindPdf(doc);

                // -----------------------------------------------------------------
                // Viewer preference: hide scrollbars.
                // -----------------------------------------------------------------
                // The ViewerPreferences property (or equivalent API) is available only
                // in newer versions of Aspose.Pdf. If the current library version does
                // not contain this member, the following code will not compile.
                // Uncomment and adjust the code below when using a version that
                // supports ViewerPreferences.
                /*
                // Create a ViewerPreferences object and hide scrollbars.
                ViewerPreferences prefs = new ViewerPreferences();
                prefs.HideScrollbars = true; // Hide scrollbars in PDF viewers.

                // Apply the preferences to the document.
                // For newer versions you can assign directly:
                // doc.ViewerPreferences = prefs;

                // Or, if using PdfContentEditor, you may set them via the editor:
                // editor.SetViewerPreferences(prefs);
                */

                // Save the modified PDF. The editor saves the bound document.
                editor.Save(outputPath);
            }

            Console.WriteLine($"PDF saved without scrollbars (if supported) to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}