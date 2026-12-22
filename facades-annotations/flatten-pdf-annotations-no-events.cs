// Flatten PDF Annotations without Triggering Events
//
// Shows how to disable CallEvents, flatten all annotations in a PDF using PdfAnnotationEditor, and
// save the flattened document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;
// Alias the nested FlattenSettings type to avoid ambiguity with Aspose.Pdf.Facades.Form
using FlattenSettings = Aspose.Pdf.Forms.Form.FlattenSettings;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "flattened.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create flatten settings with CallEvents disabled
        var settings = new FlattenSettings
        {
            CallEvents = false
        };

        // Bind the PDF, flatten annotations using the settings, and save
        var editor = new PdfAnnotationEditor();
        editor.BindPdf(inputPath);
        editor.FlatteningAnnotations(settings); // correct method name and overload
        editor.Save(outputPath);
        editor.Close();

        Console.WriteLine($"Annotations flattened and saved to '{outputPath}'.");
    }
}
