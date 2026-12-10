// Export and Import XFDF Form Data in a PDF
//
// Demonstrates how to export AcroForm data from a PDF to XFDF, modify a field value, import the
// updated XFDF back into the PDF, and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string exportedXfdfPath = "data.xfdf";
        const string modifiedXfdfPath = "data_modified.xfdf";
        const string outputPdfPath = "xfdf_updated.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // Load the PDF that contains an AcroForm
        using (Document doc = new Document(inputPdfPath))
        {
            // Export current form data (including AcroForm fields) to XFDF using core API
            using (FileStream exportStream = new FileStream(exportedXfdfPath, FileMode.Create, FileAccess.Write))
            {
                doc.ExportAnnotationsToXfdf(exportStream);
            }

            // Load the exported XFDF, modify a field value, and save it back
            XDocument xfdfDoc = XDocument.Load(exportedXfdfPath);

            // Example: change the value of a field named "FieldName"
            const string targetFieldName = "FieldName";
            const string newValue = "NewValue";

            XElement fieldElement = xfdfDoc
                .Descendants()
                .FirstOrDefault(e => (string)e.Attribute("name") == targetFieldName);

            if (fieldElement != null)
            {
                // XFDF stores the value in the "value" attribute or as element text
                XAttribute valueAttr = fieldElement.Attribute("value");
                if (valueAttr != null)
                {
                    valueAttr.Value = newValue;
                }
                else
                {
                    fieldElement.Value = newValue;
                }
            }
            else
            {
                Console.WriteLine($"Field '{targetFieldName}' not found in XFDF. No changes applied.");
            }

            // Save the modified XFDF to a temporary file
            xfdfDoc.Save(modifiedXfdfPath);

            // Import the modified XFDF back into the PDF form using core API
            using (FileStream importStream = new FileStream(modifiedXfdfPath, FileMode.Open, FileAccess.Read))
            {
                doc.ImportAnnotationsFromXfdf(importStream);
            }

            // Save the updated PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPdfPath}'.");
    }
}
