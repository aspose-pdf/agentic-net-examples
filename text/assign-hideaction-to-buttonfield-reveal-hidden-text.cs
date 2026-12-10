// Reveal Hidden Text with HideAction on Button Exit
//
// Loads a PDF, finds a button form field, and assigns a HideAction to its OnExit event to show a
// hidden text field when the button loses focus, then saves the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the button field by its name (replace "MyButton" with the actual name)
            ButtonField button = doc.Form["MyButton"] as ButtonField;
            if (button == null)
            {
                Console.Error.WriteLine("Button field 'MyButton' not found.");
                return;
            }

            // Name of the field that should be revealed (replace "HiddenText" with the actual name)
            string targetFieldName = "HiddenText";

            // Create a HideAction that will SHOW the target field when the button loses focus (OnExit)
            // HideAction constructor takes the target field name (or an array of names) and a bool indicating hide (true) or show (false).
            HideAction revealAction = new HideAction(targetFieldName, false);

            // Assign the action to the button's OnExit event
            button.Actions.OnExit = revealAction;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with HideAction assigned: {outputPath}");
    }
}
