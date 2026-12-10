// Add a Button Field with First Page GoTo Action to PDF
//
// Loads an existing PDF, creates a button form field named "First", sets its border and color,
// assigns a GoToAction to navigate to the first page, adds the button to the form, and saves the
// modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations; // for GoToAction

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Define the button's rectangle (position and size)
            var rect = new Aspose.Pdf.Rectangle(100, 600, 200, 650);

            // Create a button field on the first page
            ButtonField button = new ButtonField(doc.Pages[1], rect)
            {
                // Set the alternate name as required
                AlternateName = "First"
            };

            // Set a solid black border with width 1 (Border requires the parent annotation)
            button.Border = new Border(button) { Width = 1 };
            button.Color = Aspose.Pdf.Color.Black;

            // Assign an action that navigates to the first page (use OnActivated, not Action)
            button.OnActivated = new GoToAction(doc.Pages[1]);

            // Add the button to the document's form collection
            doc.Form.Add(button);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
