// Check a Checkbox Field in a PDF
//
// Loads a PDF document, locates a checkbox form field named 'Checkbox1', marks it as checked, and
// saves the modified file as Checked.pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "Checked.pdf";
        const string checkBoxName = "Checkbox1";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document.
        Document doc = new Document(inputPath);

        // Retrieve the checkbox field from the form fields collection.
        var checkBox = doc.Form[checkBoxName] as CheckboxField;
        if (checkBox == null)
        {
            Console.Error.WriteLine($"Checkbox field '{checkBoxName}' not found.");
            return;
        }

        // Mark the checkbox as checked.
        checkBox.Checked = true; // alternatively: checkBox.Value = "On";

        // Save the modified PDF.
        doc.Save(outputPath);
    }
}
