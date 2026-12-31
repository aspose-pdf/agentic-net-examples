// Delete List Item from PDF Form ListBox
//
// Shows how to open a PDF form, remove a specific list item from a ListBox field, and save the
// modified PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "feedback_template.pdf";
        const string outputPath = "cleaned_rating.pdf";

        // Verify the source PDF exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable, so use a using block.
        using (var editor = new FormEditor())
        {
            // Load the PDF into the editor.
            editor.BindPdf(inputPath);

            // Remove the list item "Bad" from the ListBox field named "Rating".
            // The correct method name is DelListItem, not DeleteListBoxItem.
            editor.DelListItem("Rating", "Bad");

            // Save the updated PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Saved cleaned PDF to '{outputPath}'.");
    }
}
