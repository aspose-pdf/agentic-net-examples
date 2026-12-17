// Create Interactive Tagged Form Field in PDF
//
// Demonstrates how to add an interactive text box to a PDF, register it in the AcroForm, create a
// /Form structure element, link them, and save the document as a tagged PDF for accessibility.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // Border, BorderStyle, DefaultAppearance, AnnotationFlags
using Aspose.Pdf.Forms;       // TextBoxField and other form types
using Aspose.Pdf.Tagged;      // Tagged‑content API
using Aspose.Pdf.LogicalStructure; // StructureElement and FormElement

class Program
{
    static void Main()
    {
        const string outputPath = "interactive_tagged_form.pdf";

        // Create a new PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document())
        {
            // Add a single blank page.
            Page page = doc.Pages.Add();

            // -----------------------------------------------------------------
            // 1. Create an interactive text box field and register it in the AcroForm.
            // -----------------------------------------------------------------
            // Define the field rectangle (llx, lly, urx, ury).
            Aspose.Pdf.Rectangle fieldRect = new Aspose.Pdf.Rectangle(100, 600, 300, 630);

            // Create the text box field on the page.
            TextBoxField txtField = new TextBoxField(page, fieldRect);
            txtField.PartialName = "SampleTextBox";          // field name
            txtField.Value = "Enter text here";               // default value

            // Configure visual appearance.
            txtField.Characteristics.Background = System.Drawing.Color.LightGray; // background colour
            txtField.Characteristics.Border = System.Drawing.Color.Black;          // border colour (optional)
            txtField.Border = new Border(txtField)
            {
                Style = BorderStyle.Solid,
                Width = 1
            };

            // Register the field in the document's AcroForm (visible on page 1).
            doc.Form.Add(txtField, 1);

            // -----------------------------------------------------------------
            // 2. Create a /Form structure element and attach it to the tagged tree.
            // -----------------------------------------------------------------
            ITaggedContent taggedContent = doc.TaggedContent;

            // Ensure the document is marked as tagged.
            taggedContent.SetTitle("Interactive Tagged PDF");
            taggedContent.SetLanguage("en-US");

            // Get the root element of the structure tree.
            StructureElement root = taggedContent.RootElement;

            // Create a FormElement (represents a /Form structure element).
            FormElement formStruct = taggedContent.CreateFormElement();
            formStruct.AlternativeText = "User input field";

            // Attach the FormElement to the root of the structure tree.
            root.AppendChild(formStruct);

            // -----------------------------------------------------------------
            // 3. Link the interactive field to the /Form structure element.
            // -----------------------------------------------------------------
            formStruct.Tag(txtField); // associate the field with the structure element

            // -----------------------------------------------------------------
            // 4. Save the PDF.
            // -----------------------------------------------------------------
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with interactive form and tagged structure saved to '{outputPath}'.");
    }
}
