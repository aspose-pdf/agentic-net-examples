// Set PDF Form Field Appearance Using AnnotationFlags
//
// Shows how to open an existing PDF, change the appearance of a form field by applying annotation
// flags, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath  = "order.pdf";
        const string outputPath = "appearance_set.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor is a Facades class used to manipulate form fields.
        FormEditor formEditor = new FormEditor();

        // Bind the existing PDF document.
        formEditor.BindPdf(inputPath);

        // Set the appearance of the field "OrderNumber" using AnnotationFlags.
        // "Visible" is the default state, so we only need to set the printable flag.
        AnnotationFlags flags = AnnotationFlags.Print; // printable and visible (default)
        formEditor.SetFieldAppearance("OrderNumber", flags);

        // Save the modified PDF.
        formEditor.Save(outputPath);

        Console.WriteLine($"Field appearance updated and saved to '{outputPath}'.");
    }
}
