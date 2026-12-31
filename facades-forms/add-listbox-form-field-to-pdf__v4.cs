// Add ListBox Field to Existing PDF
//
// Shows how to open an existing PDF, insert a ListBox form field on page one, and save the modified
// document using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "questionnaire.pdf";
        const string outputPath = "choices.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Rectangle coordinates for the ListBox (llx, lly, urx, ury)
        float llx = 100f, lly = 500f, urx = 250f, ury = 600f;

        // Items to display in the ListBox
        string[] items = { "Option A", "Option B", "Option C" };

        using (FormEditor editor = new FormEditor())
        {
            // Bind the existing PDF document
            editor.BindPdf(inputPath);

            // Provide the items that will be used for ListBox (or ComboBox) fields
            editor.Items = items;

            // Add a ListBox field named "Choices" on page 1
            editor.AddField(FieldType.ListBox, "Choices", 1, llx, lly, urx, ury);

            // Save the modified PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"ListBox field added and saved to '{outputPath}'.");
    }
}
