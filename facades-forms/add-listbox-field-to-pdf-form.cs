// Add ListBox Field to PDF Form Using FormEditor
//
// Shows how to bind a PDF to FormEditor, insert a ListBox form field on a specific page, populate
// it with shift time options, and save the modified PDF.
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
        const string inputPath = "schedule_form_v1.pdf";
        const string outputPath = "shift_times.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Bind the PDF to FormEditor and add a ListBox field on page 2
        using (FormEditor formEditor = new FormEditor())
        {
            formEditor.BindPdf(inputPath);

            // Define the rectangle where the ListBox will appear (llx, lly, urx, ury)
            float llx = 100f;
            float lly = 500f;
            float urx = 300f;
            float ury = 600f;

            // Items to display in the ListBox
            string[] items = new string[]
            {
                "08:00-12:00",
                "12:00-16:00",
                "16:00-20:00",
                "20:00-00:00"
            };

            // Add the ListBox field named "ShiftTimes" on page 2
            formEditor.AddField(FieldType.ListBox, "ShiftTimes", 2, llx, lly, urx, ury);

            // Populate the ListBox with its items
            foreach (var item in items)
            {
                formEditor.AddListItem("ShiftTimes", item);
            }

            // Save the modified PDF
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"ListBox field added and saved to '{outputPath}'.");
    }
}
