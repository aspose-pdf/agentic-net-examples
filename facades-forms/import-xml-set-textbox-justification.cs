// Import XML Data into PDF Form and Set Textbox Justification
//
// Demonstrates loading a PDF form, importing field values from an XML file using
// Aspose.Pdf.Facades.Form, adjusting the horizontal alignment of a specific textbox field, and
// saving the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;
using System.Drawing; // for System.Drawing.Color if needed

class Program
{
    static void Main()
    {
        const string pdfPath = "template.pdf";   // source PDF with form fields
        const string xmlDataPath = "data.xml";   // XML containing field values
        const string outputPath = "output.pdf"; // result PDF
        const string textboxName = "TextBox1";   // name of the textbox to modify

        // Verify input files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(xmlDataPath))
        {
            Console.Error.WriteLine($"XML data not found: {xmlDataPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(pdfPath))
        {
            // Use the Form facade (Aspose.Pdf.Facades.Form) to import XML data.
            // Fully qualify the type to avoid the ambiguity with Aspose.Pdf.Forms.Form.
            using (Aspose.Pdf.Facades.Form formFacade = new Aspose.Pdf.Facades.Form(doc))
            using (FileStream xmlStream = File.OpenRead(xmlDataPath))
            {
                formFacade.ImportXml(xmlStream);

                // After importing the data, adjust the justification of the desired textbox.
                var textBox = doc.Form?.Fields?.FirstOrDefault(f => f.FullName == textboxName) as TextBoxField;
                if (textBox != null)
                {
                    // Text alignment for a TextBoxField is controlled via TextHorizontalAlignment.
                    // Aspose.Pdf.HorizontalAlignment enum: Left = 0, Center = 1, Right = 2.
                    textBox.TextHorizontalAlignment = HorizontalAlignment.Center; // center the text
                }
                else
                {
                    Console.Error.WriteLine($"Textbox field '{textboxName}' not found.");
                }

                // Save the modified PDF via the facade.
                formFacade.Save(outputPath);
            }
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
