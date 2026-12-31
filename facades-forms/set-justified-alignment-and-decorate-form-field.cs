// Set Justified Alignment and Decorate a PDF Form Field
//
// Demonstrates binding a PDF with FormEditor, setting the "Comments" field to justified alignment,
// applying visual decoration via FormFieldFacade, and saving the modified PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for System.Drawing.Color
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "CommentsJustified.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Bind the PDF with FormEditor
        using (FormEditor formEditor = new FormEditor())
        {
            formEditor.BindPdf(inputPath);

            // Set justified alignment for the "Comments" field
            formEditor.SetFieldAlignment("Comments", (int)Aspose.Pdf.HorizontalAlignment.Justify);

            // Prepare visual decoration via FormFieldFacade
            formEditor.Facade = new FormFieldFacade
            {
                BorderColor = System.Drawing.Color.LightGray,
                BorderWidth = 1,
                BackgroundColor = System.Drawing.Color.FromArgb(
                    (int)(0.9 * 255), // R
                    (int)(0.9 * 255), // G
                    (int)(0.95 * 255) // B
                )
            };

            // Apply the decoration to the existing field
            formEditor.DecorateField("Comments");

            // Save the modified PDF
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Saved justified comments PDF to '{outputPath}'.");
    }
}
