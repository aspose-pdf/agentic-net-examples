// Embed XMP Metadata into PDF
//
// Loads an existing PDF, injects custom XMP metadata from an XML string, and saves the updated
// document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_with_xmp.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Sample XMP metadata XML
        string xmpXml = @"<?xpacket begin='﻿' id='W5M0MpCehiHzreSzNTczkc9d'?>
<x:xmpmeta xmlns:x='adobe:ns:meta/'>
  <rdf:RDF xmlns:rdf='http://www.w3.org/1999/02/22-rdf-syntax-ns#'>
    <rdf:Description rdf:about=''
      xmlns:dc='http://purl.org/dc/elements/1.1/'>
      <dc:title>
        <rdf:Alt>
          <rdf:li xml:lang='x-default'>Sample PDF Title</rdf:li>
        </rdf:Alt>
      </dc:title>
      <dc:creator>
        <rdf:Seq>
          <rdf:li>John Doe</rdf:li>
        </rdf:Seq>
      </dc:creator>
      <dc:description>
        <rdf:Alt>
          <rdf:li xml:lang='x-default'>Sample PDF with XMP metadata.</rdf:li>
        </rdf:Alt>
      </dc:description>
    </rdf:Description>
  </rdf:RDF>
</x:xmpmeta>
<?xpacket end='w'?>";

        // Load the PDF document
        Document pdf = new Document(inputPath);

        // Convert the XML string to a UTF‑8 stream and embed it as XMP metadata
        using (MemoryStream xmpStream = new MemoryStream(Encoding.UTF8.GetBytes(xmpXml)))
        {
            pdf.SetXmpMetadata(xmpStream);
        }

        // Save the updated PDF
        pdf.Save(outputPath);

        Console.WriteLine($"XMP metadata embedded and saved to '{outputPath}'.");
    }
}
