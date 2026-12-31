// Add Multiple Items to a ListBox in a PDF Form
//
// Demonstrates opening a PDF form (or creating a placeholder), using FormEditor to add a ListBox
// field if needed, populating it with several items, and saving the result.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        // Paths to the source form PDF and the output PDF
        const string inputPath  = "form_template.pdf";
        const string outputPath = "multi_items.pdf";

        // Name of the ListBox field inside the PDF form
        const string listBoxFieldName = "myListBox";

        // Items to be added to the ListBox
        string[] listItems = new string[]
        {
            "Option A",
            "Option B",
            "Option C",
            "Option D"
        };

        // ------------------------------------------------------------
        // Ensure the source PDF exists. If it does not, create a minimal
        // PDF with a single page and an empty ListBox field that we can
        // later populate.
        // ------------------------------------------------------------
        Document pdfDoc;
        if (!File.Exists(inputPath))
        {
            pdfDoc = new Document();
            Page page = pdfDoc.Pages.Add();
            // Create a ListBox field at an arbitrary position (llx, lly, urx, ury)
            var listBox = new ListBoxField(page, new Rectangle(100, 500, 300, 600))
            {
                PartialName = listBoxFieldName,
                Exportable = true // corrected property name
            };
            pdfDoc.Form.Add(listBox, 1);
            // Save the placeholder PDF so that subsequent runs can use it.
            pdfDoc.Save(inputPath);
        }
        else
        {
            pdfDoc = new Document(inputPath);
        }

        // ------------------------------------------------------------
        // Use FormEditor with a Document instance (preferred over BindPdf).
        // ------------------------------------------------------------
        using (FormEditor editor = new FormEditor(pdfDoc))
        {
            // If the ListBox does not exist, create it. The AddField call
            // will silently ignore the request if the field already exists.
            // Parameters: field type, field name, page number, llx, lly, urx, ury
            editor.AddField(FieldType.ListBox, listBoxFieldName, 1, 100, 500, 200, 600);

            // Add each item to the ListBox (appends to any existing items)
            foreach (var item in listItems)
            {
                editor.AddListItem(listBoxFieldName, item);
            }

            // Save the modified PDF to the desired output path
            editor.Save(outputPath);
        }

        Console.WriteLine($"ListBox items added and saved to '{outputPath}'.");
    }
}
