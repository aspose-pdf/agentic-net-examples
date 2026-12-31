// Fill PDF TextBox Form Field with Aspose.Pdf
//
// Loads a PDF, finds the textbox form field named 'Text1', sets its value to 'Sample text', and
// saves the modified document as Filled.pdf.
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
        const string outputPath = "Filled.pdf";
        const string fieldName = "Text1";
        const string fieldValue = "Sample text";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Set the value of the form field using the Document.Form indexer
        // Prefer the specific field type (e.g., TextBoxField) when known
        var textBox = doc.Form[fieldName] as TextBoxField;
        if (textBox != null)
        {
            textBox.Value = fieldValue;
        }
        else
        {
            // Fallback to generic Field if the specific type is not available
            var genericField = doc.Form[fieldName] as Field;
            if (genericField != null)
                genericField.Value = fieldValue;
            else
                Console.Error.WriteLine($"Form field '{fieldName}' not found.");
        }

        // Save the modified PDF
        doc.Save(outputPath);
        Console.WriteLine($"Filled PDF saved to '{outputPath}'.");
    }
}
