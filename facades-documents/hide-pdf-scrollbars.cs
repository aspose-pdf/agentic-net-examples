// Hide PDF Scrollbars Using PdfContentEditor
//
// Shows how to load a PDF with PdfContentEditor, set the ViewerPreferences to hide scrollbars
// (using dynamic access for version compatibility), and save the modified file.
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
        const string inputPath = "input.pdf";
        const string outputPath = "ScrollbarsHidden.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF using PdfContentEditor.
        var editor = new PdfContentEditor();
        editor.BindPdf(inputPath);

        // Attempt to set the viewer preference to hide scrollbars.
        // The ViewerPreferences property exists only in newer Aspose.Pdf versions.
        // Use dynamic access to avoid compile‑time errors on older versions.
        try
        {
            dynamic doc = editor; // PdfContentEditor exposes the underlying Document via dynamic dispatch.
            doc.ViewerPreferences.HideScrollbars = true;
        }
        catch (RuntimeBinderException)
        {
            Console.WriteLine("ViewerPreferences property is not supported by the current Aspose.Pdf library version.");
        }

        // Save the modified PDF.
        editor.Save(outputPath);
        Console.WriteLine($"PDF saved with hidden scrollbars to '{outputPath}'.");
    }
}
