// Remove List Box Item from PDF using FormEditor
//
// Shows how to bind a PDF with FormEditor, locate a ListBox field, delete a specific option
// (Canada) and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "source.pdf";
        const string outputPath = "output091.pdf";
        const string listBoxName = "CountryList";
        const string itemToRemove = "Canada";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF to inspect the list box options.
        Document doc = new Document(inputPath);
        ListBoxField listBox = doc.Form[listBoxName] as ListBoxField;
        if (listBox == null)
        {
            Console.Error.WriteLine($"List box '{listBoxName}' not found or is not a ListBoxField.");
            return;
        }

        // Check whether the option exists.
        bool hasItem = listBox.Options.Cast<Option>()
                         .Any(o => string.Equals(o.Name, itemToRemove, StringComparison.Ordinal));

        if (!hasItem)
        {
            Console.WriteLine($"Item '{itemToRemove}' not found in list box '{listBoxName}'.");
            doc.Save(outputPath);
            return;
        }

        // Remove the item using FormEditor.
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(inputPath);
            // DelListItem expects the field name and the option's display name.
            editor.DelListItem(listBoxName, itemToRemove);
            editor.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved as '{outputPath}'.");
    }
}
