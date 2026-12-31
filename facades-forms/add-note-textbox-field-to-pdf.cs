// Add Note TextBox Field to PDF
//
// Shows how to open an existing PDF, create a multiline TextBox form field as a note near the
// title, set its value, and save the updated document using Aspose.Pdf.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "NoteAdded.pdf";
        const string fieldName  = "NoteField";
        const string sampleNote = "This is a sample note.";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF document.
        Document doc = new Document(inputPath);

        // Define a rectangle (lower‑left X/Y, upper‑right X/Y) where the note field will be placed.
        // Coordinates are in points (1 point = 1/72 inch).
        Rectangle rect = new Rectangle(
            llx: 50,   // lower‑left X
            lly: 750,  // lower‑left Y
            urx: 550,  // upper‑right X
            ury: 800   // upper‑right Y
        );

        // Create a multiline text box (note field).
        TextBoxField noteField = new TextBoxField(doc.Pages[1], rect)
        {
            PartialName = fieldName,
            Value = sampleNote,
            Multiline = true
        };

        // Add the field to the document's form (page numbers are 1‑based).
        doc.Form.Add(noteField, 1);

        // Save the modified PDF.
        doc.Save(outputPath);

        Console.WriteLine($"Note field added and saved to '{outputPath}'.");
    }
}
