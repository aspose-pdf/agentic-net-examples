// Extract XMP Metadata from PDF
//
// Demonstrates how to read XMP metadata from a PDF using Aspose.Pdf.Facades, parse the XML, and
// export each metadata field to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using System.Xml.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputMetadata = "metadata.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // PdfXmpMetadata provides methods to read XMP metadata from a PDF.
        PdfXmpMetadata xmp = new PdfXmpMetadata();

        // GetXmpMetadata returns a byte[]; convert it to a string using UTF‑8 encoding.
        byte[] xmpBytes = xmp.GetXmpMetadata(inputPdf);
        if (xmpBytes == null || xmpBytes.Length == 0)
        {
            Console.WriteLine("No XMP metadata found in the PDF.");
            return;
        }
        string xmpXml = Encoding.UTF8.GetString(xmpBytes);

        // Parse the XML to enumerate individual metadata fields.
        XDocument xmlDoc = XDocument.Parse(xmpXml);

        using (StreamWriter writer = new StreamWriter(outputMetadata))
        {
            // Write each leaf element (name/value) to the output file.
            foreach (XElement element in xmlDoc.Descendants())
            {
                if (!element.HasElements && !string.IsNullOrWhiteSpace(element.Value))
                {
                    writer.WriteLine($"{element.Name.LocalName}: {element.Value}");
                }
            }
        }

        Console.WriteLine($"Metadata exported to '{outputMetadata}'.");
    }
}