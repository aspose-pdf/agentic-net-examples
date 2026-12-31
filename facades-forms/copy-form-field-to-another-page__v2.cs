// Copy PDF Form Field to Another Page
//
// Shows how to read a form field value with the Form facade, duplicate the field on a different
// page using FormEditor, and save the resulting combined PDF.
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
        const string inputPath = "source.pdf";
        const string outputPath = "combined.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // -------------------------------------------------------------------
        // 1. Read the value of the existing field "EmployeeID" using the Form
        //    facade (FormEditor cannot read field values).
        // -------------------------------------------------------------------
        string fieldValue;
        using (Form form = new Form())
        {
            form.BindPdf(inputPath);
            fieldValue = form.GetField("EmployeeID") ?? string.Empty;
        }

        // -------------------------------------------------------------------
        // 2. Add a copy of the field on page 2 using FormEditor.
        //    Use the AddField overload that accepts an initial value.
        // -------------------------------------------------------------------
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            // Rectangle for the new field (points, 1/72 inch).
            float llx = 100f; // lower‑left X
            float lly = 500f; // lower‑left Y
            float urx = 300f; // upper‑right X
            float ury = 520f; // upper‑right Y

            // Add a text field named "EmployeeIDCopy" on page 2 with the copied value.
            editor.AddField(FieldType.Text, "EmployeeIDCopy", fieldValue, 2, llx, lly, urx, ury);

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Combined PDF saved to '{outputPath}'.");
    }
}
