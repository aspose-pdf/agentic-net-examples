// Add Note TextBox Field Under Summary in PDF
//
// Demonstrates loading a PDF, creating a multiline TextBox form field positioned under a summary
// section, customizing its appearance, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // Border, BorderStyle
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "NoteUnderSummary.pdf";
        const string fieldName = "NoteField";
        const string noteText = "This is a note under the summary.";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Define the rectangle where the note field will be placed (coordinates in points)
            // Adjust these values to position the field under the "Summary" section as needed
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create the text box field (multiline)
            TextBoxField noteField = new TextBoxField(doc.Pages[1], rect);
            noteField.PartialName = fieldName;
            noteField.Value = noteText;
            noteField.Multiline = true;

            // Set visual appearance using the correct APIs
            // Background colour (System.Drawing.Color)
            noteField.Characteristics.Background = System.Drawing.Color.LightGray;
            // Border colour (System.Drawing.Color)
            noteField.Characteristics.Border = System.Drawing.Color.DarkGray;
            // Border width and style – requires the Border class from Aspose.Pdf.Annotations
            noteField.Border = new Border(noteField)
            {
                Width = 1,
                Style = BorderStyle.Solid
            };

            // Add the field to the document's form (page 1)
            doc.Form.Add(noteField, 1);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
