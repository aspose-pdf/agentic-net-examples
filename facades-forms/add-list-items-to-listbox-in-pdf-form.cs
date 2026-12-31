// Add Weekday and Weekend Options to ListBox in PDF Form
//
// Loads a PDF form, retrieves the ListBox field named 'DayType', adds the options 'Weekday' and
// 'Weekend', optionally selects the first item, and saves the updated PDF.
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
        const string inputPath = "schedule_form.pdf";
        const string outputPath = "daytype.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Retrieve the ListBox field named "DayType"
        ListBoxField dayTypeField = doc.Form["DayType"] as ListBoxField;
        if (dayTypeField == null)
        {
            Console.Error.WriteLine("ListBox field 'DayType' not found in the form.");
            return;
        }

        // Clear any existing options (if needed) and add the required items
        // Aspose.Pdf does not expose a direct Clear method; we can delete known options first.
        // For simplicity, we just add the needed options – duplicate entries are ignored.
        dayTypeField.AddOption("Weekday");
        dayTypeField.AddOption("Weekend");

        // Optionally set a default selected item (first item)
        dayTypeField.SelectedItems = new[] { 1 }; // 1‑based index

        // Save the modified PDF
        doc.Save(outputPath);

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
