// Create PDF from XML with HtmlFragment, Table, and Image
//
// The example builds an XML document that defines a PDF page containing an HTML fragment, a table,
// and an image, then loads it with Aspose.Pdf's XmlLoadOptions and saves the resulting PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths for the output PDF and the image used in the XML.
        const string outputPdfPath = "combined.pdf";
        const string imagePath = "sample.jpg";

        // Verify that the image file exists before creating the XML.
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Build an XML string that defines a PDF document containing
        // an HtmlFragment, a Table, and an Image element.
        string xmlContent = $@"<?xml version='1.0' encoding='utf-8'?>
<PdfDocument>
  <Page>
    <HtmlFragment>
      <Html><p>This is an HTML fragment embedded in the PDF.</p></Html>
    </HtmlFragment>
    <Table>
      <Row>
        <Cell><Paragraph>Cell 1</Paragraph></Cell>
        <Cell><Paragraph>Cell 2</Paragraph></Cell>
      </Row>
      <Row>
        <Cell><Paragraph>Cell 3</Paragraph></Cell>
        <Cell><Paragraph>Cell 4</Paragraph></Cell>
      </Row>
    </Table>
    <Image>
      <File>{imagePath}</File>
    </Image>
  </Page>
</PdfDocument>";

        // Load the XML into a PDF Document using XmlLoadOptions.
        byte[] xmlBytes = Encoding.UTF8.GetBytes(xmlContent);
        using (MemoryStream xmlStream = new MemoryStream(xmlBytes))
        {
            XmlLoadOptions loadOptions = new XmlLoadOptions();

            // The XmlLoadOptions tells Aspose.Pdf to treat the stream as XML.
            using (Document pdfDoc = new Document(xmlStream, loadOptions))
            {
                // Save the resulting PDF.
                pdfDoc.Save(outputPdfPath);
            }
        }

        Console.WriteLine($"PDF successfully created at '{outputPdfPath}'.");
    }
}