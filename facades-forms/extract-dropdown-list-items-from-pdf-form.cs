// Extract Dropdown List Items from PDF Form and Save to Text File
//
// Loads a PDF, accesses a ListBox (dropdown) form field, extracts its option names, and writes them
// line‑by‑line to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;                     // Document class
using Aspose.Pdf.Forms;               // ListBoxField, Option, etc.

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "countries.txt";
        const string fieldName = "Country";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document using Aspose.Pdf.Document (not the Facade Form class)
        Document pdfDocument = new Document(inputPdf);

        // Retrieve the field from the document's Form collection
        var field = pdfDocument.Form[fieldName] as ListBoxField;
        if (field == null)
        {
            Console.Error.WriteLine($"Field '{fieldName}' not found or is not a list box.");
            return;
        }

        // Extract the display names (or export values) from the field's Options collection
        string[] items = field.Options
                              .Cast<Option>()
                              .Select(o => o.Name)   // use o.Value if you need the export value
                              .ToArray();

        // Write each item on a separate line
        File.WriteAllLines(outputTxt, items);

        Console.WriteLine($"Dropdown items saved to '{outputTxt}'.");
    }
}
