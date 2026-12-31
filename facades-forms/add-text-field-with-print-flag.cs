// Add Text Field with Appearance Flag to PDF
//
// Shows how to use FormEditor to insert a text box field into an existing PDF, set an annotation
// appearance flag (e.g., Print), and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Forms; // needed for TextBoxField

class Program
{
    static void Main()
    {
        const string inputPath = "draft.pdf";
        const string outputPath = "flagged.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // ---------------------------------------------------------------------
        // 1. Use FormEditor to add a new text field named "Comments" and set
        //    an appearance flag (e.g., Print) on its underlying annotation.
        // ---------------------------------------------------------------------
        using (FormEditor editor = new FormEditor())
        {
            // Bind the source PDF.
            editor.BindPdf(inputPath);

            // Rectangle coordinates for the field (float values are required).
            float llx = 100f, lly = 500f, urx = 300f, ury = 520f;
            int pageNumber = 1;
            string fieldName = "Comments";

            // Add an empty text field.
            editor.AddField(FieldType.Text, fieldName, pageNumber, llx, lly, urx, ury);

            // Retrieve the field that was just added. The Form collection is
            // available via editor.Document.Form.
            if (editor.Document?.Form != null && editor.Document.Form[fieldName] is TextBoxField txtField)
            {
                // TextBoxField itself is a WidgetAnnotation (and therefore an Annotation).
                // Set the desired appearance flag(s). Here we set the Print flag as an example.
                txtField.Flags = AnnotationFlags.Print;
            }

            // Save the PDF with the flag applied.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Flagged PDF saved to '{outputPath}'.");
    }
}
