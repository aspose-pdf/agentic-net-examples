// Fill Multiline Text into PDF Form Field
//
// Loads a PDF, retrieves the 'Description' form field, assigns a multiline string to it, and saves
// the updated document as Multiline.pdf.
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
        const string outputPath = "Multiline.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document.
        Document pdfDocument = new Document(inputPath);

        // Multiline text to insert into the "Description" textbox.
        string multilineText = "Line 1\r\nLine 2\r\nLine 3\r\nThis is a longer paragraph that spans multiple lines.";

        // The Form indexer returns a WidgetAnnotation; cast it to Field (or a concrete field type).
        Field descriptionField = pdfDocument.Form["Description"] as Field;
        if (descriptionField != null)
        {
            descriptionField.Value = multilineText;
        }
        else
        {
            Console.Error.WriteLine("Field 'Description' not found or is not a form field.");
        }

        // Save the modified PDF.
        pdfDocument.Save(outputPath);

        Console.WriteLine($"Multiline PDF saved to '{outputPath}'.");
    }
}
