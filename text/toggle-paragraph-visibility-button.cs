// Toggle Paragraph Visibility with ButtonField
//
// Loads an existing PDF, adds a TextBoxField as a paragraph, and creates a ButtonField with
// JavaScript actions that hide the paragraph on mouse press and show it on release, then saves the
// updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // needed for System.Drawing.Color used in DefaultAppearance
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // JavascriptAction
using Aspose.Pdf.Forms;   // TextBoxField, ButtonField

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block (deterministic disposal)
        using (Document doc = new Document(inputPath))
        {
            // Get the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // -----------------------------------------------------------------
            // Create a TextBoxField that will act as the paragraph to show/hide
            // -----------------------------------------------------------------
            // Define the rectangle for the paragraph field (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle paraRect = new Aspose.Pdf.Rectangle(100, 600, 500, 650);
            TextBoxField paragraphField = new TextBoxField(page, paraRect);
            paragraphField.PartialName = "para1";
            // Set the displayed text (the paragraph content) – use Value, not Text
            paragraphField.Value = "This is a sample paragraph whose visibility will be toggled.";
            // Add the field to the document's AcroForm (not to page.Annotations)
            doc.Form.Add(paragraphField, 1);

            // ---------------------------------------------------------------
            // Create a ButtonField that will control the visibility of the paragraph
            // ---------------------------------------------------------------
            Aspose.Pdf.Rectangle btnRect = new Aspose.Pdf.Rectangle(100, 500, 200, 550);
            ButtonField toggleButton = new ButtonField(page, btnRect);
            toggleButton.PartialName = "toggleBtn";
            // DefaultAppearance must be set before setting the caption (NormalCaption)
            toggleButton.DefaultAppearance = new DefaultAppearance("Helvetica", 10, System.Drawing.Color.Black);
            toggleButton.NormalCaption = "Toggle Paragraph";

            // Hide the paragraph when the mouse button is pressed (simulating OnEnter)
            toggleButton.Actions.OnPressMouseBtn = new JavascriptAction(
                "this.getField('para1').display = display.hidden;");

            // Show the paragraph when the mouse button is released (simulating OnExit)
            toggleButton.Actions.OnReleaseMouseBtn = new JavascriptAction(
                "this.getField('para1').display = display.visible;");

            // Add the button to the document's AcroForm
            doc.Form.Add(toggleButton, 1);

            // Save the modified PDF (Document.Save writes PDF regardless of extension)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with interactive button: '{outputPath}'");
    }
}
