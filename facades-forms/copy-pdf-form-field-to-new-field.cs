// Copy PDF Form Field to a New Field on a Specific Page
//
// Demonstrates loading a PDF, verifying a form field exists, copying the inner field to a new field
// name on page 1, and saving the result.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "source.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor is used for editing (adding, moving, copying) fields.
        // Reading existing field names is done via the Form facade.
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            // Verify that the source field exists.
            using (Form form = new Form())
            {
                form.BindPdf(inputPath);
                bool exists = false;
                foreach (string name in form.FieldNames)
                {
                    if (name == "FirstName")
                    {
                        exists = true;
                        break;
                    }
                }
                if (!exists)
                {
                    Console.Error.WriteLine("Field 'FirstName' not found in the source PDF.");
                    return;
                }
            }

            // Copy the inner field "FirstName" to a new field "FirstNameCopy" on page 1.
            // CopyInnerField(sourceName, destinationName, pageNumber) preserves the value and appearance.
            editor.CopyInnerField("FirstName", "FirstNameCopy", 1);

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Output PDF saved to '{outputPath}'.");
    }
}
