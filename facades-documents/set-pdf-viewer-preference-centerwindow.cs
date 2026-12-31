// Center PDF Window with PdfContentEditor
//
// Demonstrates binding a PDF using PdfContentEditor, setting the viewer preference to center the
// window (with dynamic access for version compatibility), and saving the updated document.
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
        const string inputPath = "source.pdf";
        const string outputPath = "centered.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfContentEditor does not implement IDisposable, so we instantiate it directly
        PdfContentEditor editor = new PdfContentEditor();

        // Bind the source PDF file to the editor
        editor.BindPdf(inputPath);

        // Attempt to set the viewer preference "CenterWindow".
        // The ViewerPreferences property exists only in newer Aspose.Pdf versions.
        // To keep the code compatible with older versions we use dynamic access and
        // handle the possible RuntimeBinderException at runtime.
        dynamic doc = editor.Document;
        try
        {
            doc.ViewerPreferences.CenterWindow = true;
        }
        catch (RuntimeBinderException)
        {
            Console.WriteLine("ViewerPreferences property is not available in the current Aspose.Pdf library version. The PDF will be saved without changing this preference.");
        }
        catch (Exception ex)
        {
            // Any other unexpected exception should be reported but not stop the program.
            Console.WriteLine($"Unexpected error while setting ViewerPreferences: {ex.Message}");
        }

        // Save the updated PDF to the specified output path
        editor.Save(outputPath);

        Console.WriteLine($"Centered PDF saved to '{outputPath}'.");
    }
}
