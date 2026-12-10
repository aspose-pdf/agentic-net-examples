// Add Hidden Form Field and Open‑Document JavaScript to PDF
//
// Demonstrates loading a PDF, creating a hidden text box form field, attaching a document‑level
// JavaScript action that sets the field value on open, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Javascript), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string fieldName = "hiddenField";
        const string fieldValue = "12345";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a hidden text box field on the first page.
            // The rectangle is zero‑size because the field is hidden.
            Rectangle rect = new Rectangle(0, 0, 0, 0);
            TextBoxField hiddenField = new TextBoxField(doc.Pages[1], rect)
            {
                PartialName = fieldName,
                Value = string.Empty,
                // Hide the field using AnnotationFlags.Hidden
                Flags = AnnotationFlags.Hidden
            };
            doc.Form.Add(hiddenField);

            // Add a document‑level JavaScript that runs on open.
            // It sets the hidden field's value.
            doc.OpenAction = new JavascriptAction($"this.getField('{fieldName}').value = '{fieldValue}';");

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
