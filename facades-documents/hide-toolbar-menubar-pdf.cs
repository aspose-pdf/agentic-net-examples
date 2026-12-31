// Hide Toolbar and Menubar in PDF with PdfContentEditor
//
// Demonstrates how to create a PDF, add a blank page, and use PdfContentEditor to hide the viewer's
// toolbar and menubar before saving the file.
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
        // Paths for the intermediate and final PDF files
        const string tempPath = "temp.pdf";
        const string outputPath = "ToolbarMenubarHidden.pdf";

        // -----------------------------------------------------------------
        // 1. Create a new PDF document and add a blank page
        // -----------------------------------------------------------------
        using (Document doc = new Document())
        {
            // Add a single blank page
            doc.Pages.Add();

            // Save the document to a temporary file – PdfContentEditor works with file paths
            doc.Save(tempPath);
        }

        // -----------------------------------------------------------------
        // 2. Hide toolbar and menubar using PdfContentEditor
        // -----------------------------------------------------------------
        PdfContentEditor editor = new PdfContentEditor();

        // Load the temporary PDF
        editor.BindPdf(tempPath);

        // Change viewer preferences to hide both toolbar and menubar
        // Combine the two flags with a bitwise OR
        editor.ChangeViewerPreference(ViewerPreference.HideToolbar | ViewerPreference.HideMenubar);

        // Save the modified PDF to the final output file
        editor.Save(outputPath);

        // -----------------------------------------------------------------
        // 3. Clean up the temporary file
        // -----------------------------------------------------------------
        if (File.Exists(tempPath))
        {
            File.Delete(tempPath);
        }

        Console.WriteLine($"PDF saved with hidden toolbar and menubar: {outputPath}");
    }
}
