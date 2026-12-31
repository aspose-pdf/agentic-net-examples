// Center Align a PDF Form Field with FormEditor
//
// Demonstrates how to create a PDF containing a TextBox form field, bind it with FormEditor, set
// the field's text alignment to center, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;      // <-- required for TextBoxField and other form types
using Aspose.Pdf.Text;        // <-- required for HorizontalAlignment enum

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output8.pdf";
        const string fieldName = "Comments";

        // ------------------------------------------------------------
        // Create a minimal PDF with a form field named "Comments".
        // ------------------------------------------------------------
        using (var seedDoc = new Document())
        {
            // Add a single page.
            Page page = seedDoc.Pages.Add();

            // Define the rectangle where the form field will be placed.
            // (left, bottom, right, top) – values are in points.
            var fieldRect = new Rectangle(100, 600, 300, 650);

            // Create a TextBox form field.
            var commentsField = new TextBoxField(page, fieldRect)
            {
                PartialName = fieldName,
                Value = "Initial comment"
            };

            // Add the field to the document's form collection.
            seedDoc.Form.Add(commentsField);

            // Save the placeholder PDF that will be edited later.
            seedDoc.Save(inputPath);
        }

        // ------------------------------------------------------------
        // Bind the PDF with FormEditor and set the field alignment.
        // ------------------------------------------------------------
        using (FormEditor formEditor = new FormEditor())
        {
            formEditor.BindPdf(inputPath);

            // Set the alignment of the specified form field to Center.
            // SetFieldAlignment expects an int, so cast the HorizontalAlignment enum value.
            formEditor.SetFieldAlignment(fieldName, (int)HorizontalAlignment.Center);

            // Save the modified PDF.
            formEditor.Save(outputPath);
        }
    }
}