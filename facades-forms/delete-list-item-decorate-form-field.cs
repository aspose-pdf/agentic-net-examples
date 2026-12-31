// Remove List Item and Decorate PDF Form Field
//
// Shows how to bind a PDF with FormEditor, delete the "Red" list item from a list‑box field, apply
// a light‑gray border to the field, and save the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "Colors.pdf";
        const string outputPath = "ColorsUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable, so wrap it in a using block.
        using (var editor = new FormEditor())
        {
            // Bind the existing PDF document.
            editor.BindPdf(inputPath);

            // Remove the list item "Red" from the list‑box field named "Colors".
            editor.DelListItem("Colors", "Red");

            // Decorate the field – set a light‑gray border colour.
            // Fully qualify System.Drawing.Color to avoid ambiguity with Aspose.Pdf.Color.
            editor.Facade.BorderColor = System.Drawing.Color.LightGray;
            // Apply the facade settings to the specific field.
            editor.DecorateField("Colors");

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
