// Flatten PDF Annotations with Custom Settings
//
// Shows how to flatten PDF form annotations while disabling call events and updating appearance
// streams using Aspose.Pdf's PdfAnnotationEditor and FlattenSettings.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations;
// Alias the nested FlattenSettings class to avoid ambiguity between Facades.Form and Forms.Form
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

        // Create an instance of FlattenSettings and configure the required options
        var flattenSettings = new FlattenSettings
        {
            CallEvents = false,          // Do not fire form field call events while flattening
            UpdateAppearances = true    // Re‑calculate appearance streams after flattening
        };

        // Bind the PDF to the annotation editor and flatten annotations using the settings
        using (var editor = new PdfAnnotationEditor())
        {
            editor.BindPdf(inputPath);
            editor.FlatteningAnnotations(flattenSettings);
            editor.Save(outputPath);
        }

        Console.WriteLine($"Flattened PDF saved to '{outputPath}'.");
    }
}
