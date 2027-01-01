// Embed XMP Metadata into PDF
//
// Shows how to load a PDF, create an XMP metadata packet from an XML string, embed it using
// SetXmpMetadata, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output_with_xmp.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Sample XMP metadata XML (UTF‑8 encoded)
        string xmpXml = @"<?xpacket begin='﻿' id='W5M0MpCehiHzreSzNTczkc9d'?>
<rdf:RDF xmlns:rdf='http://www.w3.org/1999/02/22-rdf-syntax-ns#'
         xmlns:dc='http://purl.org/dc/elements/1.1/'>
  <rdf:Description rdf:about=''
    dc:title='Sample PDF'
    dc:creator='John Doe'
    dc:description='PDF with embedded XMP metadata.'>
  </rdf:Description>
</rdf:RDF>
<?xpacket end='w'?>";

        // Load the PDF document
        Document pdf = new Document(inputPdf);

        // Convert the XML string to a UTF‑8 stream and embed it as XMP metadata
        using (MemoryStream xmpStream = new MemoryStream(Encoding.UTF8.GetBytes(xmpXml)))
        {
            pdf.SetXmpMetadata(xmpStream);
        }

        // Save the PDF with the new XMP packet
        pdf.Save(outputPdf);

        Console.WriteLine($"XMP metadata embedded and saved to '{outputPdf}'.");
    }
}
