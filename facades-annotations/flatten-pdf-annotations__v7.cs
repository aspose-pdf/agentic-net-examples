// Flatten PDF Form Annotations with Redactions and Hidden Buttons
//
// Demonstrates how to flatten form fields and other annotations in a PDF while applying redactions,
// hiding form buttons, and disabling call events using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;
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

        // Create an instance of FlattenSettings and configure it as required
        var flattenSettings = new FlattenSettings
        {
            CallEvents = false,          // required setting
            ApplyRedactions = true,      // enable redaction flattening
            HideButtons = true,          // hide form buttons after flattening
            UpdateAppearances = true    // optional but usually desired
        };

        // Bind the PDF to PdfAnnotationEditor, flatten annotations with the settings, and save
        using (var editor = new PdfAnnotationEditor())
        {
            editor.BindPdf(inputPath);
            editor.FlatteningAnnotations(flattenSettings);
            editor.Save(outputPath);
        }

        Console.WriteLine($"Flattened PDF saved to '{outputPath}'.");
    }
}
