// Add Invisible Button with HideAction to PDF
//
// Demonstrates loading a PDF, placing an invisible ButtonField over a text block, assigning a
// HideAction to the OnEnter event, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations; // HideAction lives here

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
            // Choose the page that contains the text block (1‑based index)
            Page page = doc.Pages[1];

            // Define the rectangle that covers the text block (coordinates in points)
            // Adjust llx, lly, urx, ury to match the location of your text.
            Rectangle rect = new Rectangle(
                llx: 100,   // lower‑left X
                lly: 500,   // lower‑left Y
                urx: 300,   // upper‑right X
                ury: 520    // upper‑right Y
            );

            // Create an invisible button field over the rectangle
            ButtonField button = new ButtonField(page, rect);
            button.PartialName = "InvisibleButton";
            // Hide the button from the viewer (makes it invisible)
            button.Flags = AnnotationFlags.Hidden;

            // Assign a HideAction to the OnEnter event – hide the button itself when the mouse enters
            HideAction hideAction = new HideAction(button.PartialName, true);
            button.Actions.OnEnter = hideAction;

            // Add the button to the document's form collection
            doc.Form.Add(button);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with invisible button: {outputPath}");
    }
}
