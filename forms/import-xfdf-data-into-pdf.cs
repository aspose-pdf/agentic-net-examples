// Import XFDF Data into PDF AcroForm
//
// Shows how to load a PDF, parse an XFDF file, map its field values to the PDF's AcroForm fields,
// and save the updated document.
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
        const string pdfPath = "input.pdf";        // source PDF with AcroForm fields
        const string xfdfPath = "data.xfdf";        // XFDF file containing form data
        const string outputPath = "imported_xfdf.pdf";

        // Verify input files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(xfdfPath))
        {
            Console.Error.WriteLine($"XFDF not found: {xfdfPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(pdfPath))
            {
                // Parse the XFDF file (it is an XML document) and copy field values into the PDF form
                ImportXfdfData(pdfDoc, xfdfPath);

                // Save the updated PDF
                pdfDoc.Save(outputPath);
            }

            Console.WriteLine($"XFDF data imported and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Reads an XFDF file, extracts field names/values and assigns them to the corresponding
    /// fields in the provided PDF document.
    /// </summary>
    /// <param name="doc">The PDF document whose AcroForm will be populated.</param>
    /// <param name="xfdfFilePath">Path to the XFDF file.</param>
    private static void ImportXfdfData(Document doc, string xfdfFilePath)
    {
        // Load XFDF as XML. The structure is typically:
        // <xfdf><fields><field name="fieldName"><value>fieldValue</value></field>...</fields></xfdf>
        XDocument xfdfXml = XDocument.Load(xfdfFilePath);

        // Navigate to the <field> elements
        var fieldElements = xfdfXml.Descendants("field");
        foreach (var fieldElem in fieldElements)
        {
            string fieldName = (string)fieldElem.Attribute("name");
            if (string.IsNullOrEmpty(fieldName))
                continue; // skip malformed entries

            // XFDF may contain <value> or <value> as CDATA; we take the element's value.
            string fieldValue = fieldElem.Element("value")?.Value ?? string.Empty;

            // Find the matching field in the PDF form
            var pdfField = doc.Form?.Fields?.FirstOrDefault(f => f.Name == fieldName);
            if (pdfField != null)
            {
                // Most field types expose a Value property that accepts an object.
                pdfField.Value = fieldValue;
            }
            else
            {
                // If the field does not exist, you could optionally create it.
                // For this example we simply ignore missing fields.
                Console.Error.WriteLine($"Warning: field '{fieldName}' not found in PDF form.");
            }
        }
    }
}
