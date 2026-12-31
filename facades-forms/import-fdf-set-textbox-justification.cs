// Import FDF Data and Set Textbox Justification with Aspose.Pdf Facade
//
// Demonstrates how to import field values from an FDF file into a PDF form using the Form facade,
// adjust the horizontal alignment of a textbox field, and save the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;

// Alias the Facade Form class to avoid ambiguity with Aspose.Pdf.Forms.Form
using FacadeForm = Aspose.Pdf.Facades.Form;

class Program
{
    static void Main()
    {
        const string pdfPath    = "input.pdf";   // source PDF with form fields
        const string fdfPath    = "data.fdf";    // FDF file containing field values
        const string outputPath = "output.pdf"; // path for the updated PDF

        // Verify input files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(fdfPath))
        {
            Console.Error.WriteLine($"FDF not found: {fdfPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(pdfPath))
        {
            // Bind the document to the Form facade – this gives us access to FDF import/export
            using (FacadeForm formFacade = new FacadeForm(doc))
            {
                // Import field values from the FDF file into the PDF form.
                // The ImportFdf method expects a Stream in recent Aspose.Pdf versions.
                using (FileStream fdfStream = File.OpenRead(fdfPath))
                {
                    formFacade.ImportFdf(fdfStream);
                }

                // -------------------------------------------------------------------
                // Set justification (horizontal alignment) for a specific textbox field.
                // The Form facade no longer exposes SetFieldProperty. Instead we obtain
                // the field from the Document's Form collection and modify its
                // TextHorizontalAlignment property.
                // -------------------------------------------------------------------
                const string targetFieldName = "TextBox1"; // replace with your actual field name
                var textBox = doc.Form?.Fields?.FirstOrDefault(f => f.FullName == targetFieldName) as TextBoxField;
                if (textBox != null)
                {
                    // Center‑align the text inside the textbox.
                    textBox.TextHorizontalAlignment = HorizontalAlignment.Center;
                }
                else
                {
                    Console.Error.WriteLine($"Field '{targetFieldName}' not found or is not a TextBoxField.");
                }

                // Save the modified PDF to the output path
                formFacade.Save(outputPath);
            }
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
