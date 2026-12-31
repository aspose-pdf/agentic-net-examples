// Remove List Item from PDF Form using FormEditor
//
// Shows how to create a PDF with a list‑box form field and then delete a specific list item (e.g.,
// "Canada") using Aspose.Pdf.Facades.FormEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output12.pdf";
        const string fieldName = "CountryList";
        const string itemToRemove = "Canada";

        // ---------------------------------------------------------------------
        // 1. Create a minimal PDF with a list (list‑box) form field that contains
        //    the item we are going to delete. This makes the example self‑
        //    contained and avoids the FileNotFoundException seen in the
        //    original code.
        // ---------------------------------------------------------------------
        CreateSamplePdfWithListField(inputPath, fieldName);

        // ---------------------------------------------------------------------
        // 2. Use FormEditor to delete the specified list item.
        // ---------------------------------------------------------------------
        using (FormEditor editor = new FormEditor())
        {
            // Bind the source PDF (the file we just created).
            editor.BindPdf(inputPath);

            // Remove the list item. If the item does not exist the call is a
            // no‑op, which matches the original intent.
            editor.DelListItem(fieldName, itemToRemove);

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }

    /// <summary>
    /// Generates a one‑page PDF containing a list‑box form field named
    /// <paramref name="fieldName"/>. The field is populated with three
    /// choices: "USA", "Canada", and "Mexico".
    /// </summary>
    private static void CreateSamplePdfWithListField(string filePath, string fieldName)
    {
        // Create a new document and add a blank page.
        using (var doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Define the rectangle for the list box (lower‑left X, lower‑left Y,
            // upper‑right X, upper‑right Y). Values are in points (1/72 inch).
            var rect = new Rectangle(100, 600, 250, 620);

            // ListBoxField constructor takes (Page, Rectangle).
            var listBox = new ListBoxField(page, rect)
            {
                PartialName = fieldName,
                // Optional: set a default selected value (export value).
                Value = "USA"
            };

            // Populate the list with sample items using AddOption.
            listBox.AddOption("USA");
            listBox.AddOption("Canada");
            listBox.AddOption("Mexico");

            // Add the field to the document's form collection (page annotation
            // collection is handled internally by the Form collection).
            doc.Form.Add(listBox, 1);

            // Save the PDF so that FormEditor can later bind to it.
            doc.Save(filePath);
        }
    }
}
