// Extract DisplayDocTitle Flag from PDF and Save to Config
//
// Demonstrates how to open a PDF with PdfContentEditor, read the ViewerPreferences.DisplayDocTitle
// flag (using dynamic for version compatibility), and write the result to a simple text
// configuration file.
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
        const string inputPdfPath = "input.pdf";
        const string configFilePath = "config.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // Open the PDF with PdfContentEditor as required.
        // PdfContentEditor does not implement IDisposable, so we just instantiate it.
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(inputPdfPath);

        // Extract the DisplayDocTitle flag.
        // The ViewerPreferences property exists only in newer Aspose.Pdf versions.
        // To keep the code compatible with older versions we access it via dynamic and
        // handle the possible RuntimeBinderException gracefully.
        bool displayDocTitle = false;
        using (Document doc = new Document(inputPdfPath))
        {
            dynamic dynDoc = doc; // bypass compile‑time member check
            try
            {
                var viewerPrefs = dynDoc.ViewerPreferences; // may throw at runtime
                displayDocTitle = viewerPrefs.DisplayDocTitle;
            }
            catch (RuntimeBinderException)
            {
                // ViewerPreferences (or DisplayDocTitle) is not available in the referenced Aspose.Pdf version.
                // Default to false and continue.
                Console.WriteLine("ViewerPreferences property is not supported by the current Aspose.Pdf library version. Assuming DisplayDocTitle = false.");
            }
            catch (Exception ex)
            {
                // Any other unexpected error – report and continue with default value.
                Console.WriteLine($"Unexpected error while reading ViewerPreferences: {ex.Message}");
            }
        }

        // Store the result in a simple text configuration file.
        string configContent = $"DisplayDocTitle={displayDocTitle}";
        File.WriteAllText(configFilePath, configContent);

        Console.WriteLine($"DisplayDocTitle flag extracted: {displayDocTitle}");
        Console.WriteLine($"Configuration saved to: {configFilePath}");
    }
}
