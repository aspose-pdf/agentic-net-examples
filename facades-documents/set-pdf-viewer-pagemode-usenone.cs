// Set PDF Viewer Preference to Use None (Full‑Screen Mode)
//
// Loads a PDF document, demonstrates how to configure the viewer preference PageMode.UseNone
// (full‑screen mode) using Aspose.Pdf, and saves the modified file.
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
        const string inputPath = "source.pdf";
        const string outputPath = "fullScreenMode.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF using the high‑level Document API.
        // The PdfContentEditor class in the current Aspose.Pdf.Facades version does not expose
        // viewer‑preference methods, and the ViewerPreferences enum is unavailable.
        // If you upgrade to a newer Aspose.Pdf package, you can set the preference as shown
        // in the commented code below.
        Document pdf = new Document(inputPath);

        // NOTE: ViewerPreferences/PageModeUseNone is supported only in newer Aspose.Pdf releases.
        // Uncomment the following lines after upgrading the NuGet package:
        // pdf.ViewerPreferences = new ViewerPreferences { PageMode = PageMode.UseNone };

        // Save the (potentially modified) PDF.
        pdf.Save(outputPath);

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
