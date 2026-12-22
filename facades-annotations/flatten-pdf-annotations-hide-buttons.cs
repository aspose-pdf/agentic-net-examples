// Flatten PDF Form Annotations and Hide Buttons
//
// Demonstrates how to load a PDF, configure flatten settings to disable call events and hide form
// buttons, flatten the form annotations using PdfAnnotationEditor, and save the resulting PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;
// Alias to avoid ambiguity between Aspose.Pdf.Facades.Form and Aspose.Pdf.Forms.Form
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

        // Configure flatten settings: disable call events and hide form buttons
        var settings = new FlattenSettings
        {
            CallEvents = false,
            HideButtons = true
        };

        // Bind the PDF, flatten annotations with the settings, and save the result
        using (var editor = new PdfAnnotationEditor())
        {
            editor.BindPdf(inputPath);
            editor.FlatteningAnnotations(settings);
            editor.Save(outputPath);
        }

        Console.WriteLine($"Flattened PDF saved to '{outputPath}'.");
    }
}
