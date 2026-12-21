// Create PDF with Custom PageInfo via XML Binding
//
// Demonstrates how to define custom PageInfo attributes in XML, bind them to PDF form fields, and
// save the resulting PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        // Path for the output PDF
        const string outputPdfPath = "custom_pageinfo.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a single page
            Page page = doc.Pages.Add();

            // Create form fields that will receive the XML values.
            TextBoxField heightField = new TextBoxField(page, new Aspose.Pdf.Rectangle(50, 750, 200, 770))
            {
                PartialName = "Height"
            };
            doc.Form.Add(heightField, 1);

            TextBoxField widthField = new TextBoxField(page, new Aspose.Pdf.Rectangle(50, 720, 200, 740))
            {
                PartialName = "Width"
            };
            doc.Form.Add(widthField, 1);

            TextBoxField landscapeField = new TextBoxField(page, new Aspose.Pdf.Rectangle(50, 690, 200, 710))
            {
                PartialName = "IsLandscape"
            };
            doc.Form.Add(landscapeField, 1);

            TextBoxField marginField = new TextBoxField(page, new Aspose.Pdf.Rectangle(50, 660, 200, 680))
            {
                PartialName = "Margin"
            };
            doc.Form.Add(marginField, 1);

            // Build the XML containing custom PageInfo attributes
            string xmlContent = @"
<PageInfo>
    <Height>842</Height>
    <Width>595</Width>
    <IsLandscape>false</IsLandscape>
    <Margin>36</Margin>
</PageInfo>";

            // Bind the XML data to the PDF form fields.
            using (MemoryStream xmlStream = new MemoryStream(Encoding.UTF8.GetBytes(xmlContent)))
            {
                doc.BindXml(xmlStream);
            }

            // Save the resulting PDF.
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF with custom PageInfo attributes saved to '{outputPdfPath}'.");
    }
}