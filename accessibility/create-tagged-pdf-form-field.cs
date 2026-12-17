// Add Tagged Interactive TextBox Form Field to PDF
//
// Shows how to create an interactive text box, register it in the AcroForm, link it to a /Form
// structure element, and save the PDF as a tagged, accessible document.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_tagged_form.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document is tagged and set basic accessibility metadata
            ITaggedContent taggedContent = doc.TaggedContent;
            taggedContent.SetLanguage("en-US");
            taggedContent.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Get the root of the structure tree
            StructureElement root = taggedContent.RootElement;

            // -----------------------------------------------------------------
            // 1. Create an interactive text box form field on the first page
            // -----------------------------------------------------------------
            // Define the field rectangle (coordinates are in points; lower‑left to upper‑right)
            Aspose.Pdf.Rectangle fieldRect = new Aspose.Pdf.Rectangle(100, 600, 300, 630);

            // Create the text box field and configure its properties
            TextBoxField textBox = new TextBoxField(doc.Pages[1], fieldRect)
            {
                PartialName = "UserName",
                Value = "Enter name here" // use Value instead of non‑existent Text property
            };

            // Register the field in the document's AcroForm
            doc.Form.Add(textBox);

            // -----------------------------------------------------------------
            // 2. Create a /Form structure element and attach it to the tree
            // -----------------------------------------------------------------
            FormElement formStruct = taggedContent.CreateFormElement();
            formStruct.AlternativeText = "User name input field";

            // Associate the form field with the newly created structure element
            formStruct.Tag(textBox); // correct way to link a field to a /Form element

            // Attach the new Form element to the root of the tagged structure
            root.AppendChild(formStruct);

            // -----------------------------------------------------------------
            // 4. Save the modified PDF
            // -----------------------------------------------------------------
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF with form field saved to '{outputPath}'.");
    }
}
