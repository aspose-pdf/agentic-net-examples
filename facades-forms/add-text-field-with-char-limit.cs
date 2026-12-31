// Add Text Field to PDF Using FormEditor
//
// Shows how to bind a PDF with FormEditor, create a text box field named OrderID on page 1, set a
// character limit of 10, and save the modified document.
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
        const string inputPath = "source.pdf";
        const string outputPath = "output009.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Bind the source PDF with FormEditor.
        FormEditor formEditor = new FormEditor();
        formEditor.BindPdf(inputPath);

        // Get the first page of the bound document.
        Page page = formEditor.Document.Pages[1];

        // Define the rectangle for the text field (lower‑left x,y = 100,100; upper‑right x,y = 200,120).
        Rectangle rect = new Rectangle(100, 100, 200, 120);

        // Create a TextBoxField, set its name and character limit.
        TextBoxField orderField = new TextBoxField(page, rect);
        orderField.PartialName = "OrderID";
        orderField.MaxLen = 10; // correct property for character limit

        // Add the field to the PDF via the document's Form collection.
        formEditor.Document.Form.Add(orderField);

        // Save the modified PDF.
        formEditor.Save(outputPath);

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}
