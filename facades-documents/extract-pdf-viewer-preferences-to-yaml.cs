// Extract PDF Viewer Preferences and Save to YAML
//
// Shows how to load a PDF with PdfContentEditor, read the FitWindow and DisplayDocTitle viewer
// preference settings via a Document object, and write those values to a simple YAML configuration
// file.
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
        const string pdfPath = "input.pdf";
        const string yamlPath = "viewer_preferences.yaml";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF using PdfContentEditor (facade API)
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(pdfPath); // Bind the PDF to the editor

        // Extract the viewer preference settings via a Document instance.
        // PdfContentEditor does not expose these properties directly,
        // so we open the same file with Document (which implements IDisposable).
        bool fitWindow;
        bool displayDocTitle;

        using (Document doc = new Document(pdfPath))
        {
            fitWindow = doc.FitWindow;
            displayDocTitle = doc.DisplayDocTitle;
        }

        // Build simple YAML content
        string yamlContent = $"FitWindow: {fitWindow.ToString().ToLower()}{Environment.NewLine}" +
                             $"DisplayDocTitle: {displayDocTitle.ToString().ToLower()}{Environment.NewLine}";

        // Write the YAML configuration file
        File.WriteAllText(yamlPath, yamlContent);

        Console.WriteLine($"Viewer preferences saved to '{yamlPath}'.");
    }
}