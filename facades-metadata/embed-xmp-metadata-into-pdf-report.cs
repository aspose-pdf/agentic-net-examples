// Embed XMP Metadata into PDF and Generate Validation Report
//
// Demonstrates how to bind a PDF to the PdfXmpMetadata facade, add Dublin Core XMP properties, save
// the updated PDF, validate the embedded metadata, and write a simple validation report.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf   = "input.pdf";
        const string outputPdf  = "output_with_xmp.pdf";
        const string reportFile = "metadata_report.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        // ------------------------------------------------------------
        // 1. Bind the source PDF to the PdfXmpMetadata facade
        // ------------------------------------------------------------
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPdf);

        // ------------------------------------------------------------
        // 2. Register the Dublin Core namespace and add a few sample
        //    properties.  The PdfXmpMetadata API works with XmpValue
        //    objects – there are no SetXmpMetadata / SaveXmpMetadata
        //    methods.
        // ------------------------------------------------------------
        xmp.RegisterNamespaceURI("dc", "http://purl.org/dc/elements/1.1/");
        // Title
        if (xmp.Contains("dc:title")) xmp.Remove("dc:title");
        xmp.Add("dc:title", new XmpValue("Sample PDF Title"));
        // Creator / Author
        if (xmp.Contains("dc:creator")) xmp.Remove("dc:creator");
        xmp.Add("dc:creator", new XmpValue("John Doe"));
        // Description
        if (xmp.Contains("dc:description")) xmp.Remove("dc:description");
        xmp.Add("dc:description", new XmpValue("Sample description for PDF."));

        // ------------------------------------------------------------
        // 3. Persist the PDF with the new XMP packet
        // ------------------------------------------------------------
        xmp.Save(outputPdf);
        xmp.Close();

        // ------------------------------------------------------------
        // 4. Simple validation – try to read back the values we just set.
        //    If all are present the packet is considered "valid".
        // ------------------------------------------------------------
        bool isValid = true;
        var validator = new PdfXmpMetadata();
        validator.BindPdf(outputPdf);
        isValid &= validator.TryGetValue("dc:title", out XmpValue _);
        isValid &= validator.TryGetValue("dc:creator", out XmpValue _);
        isValid &= validator.TryGetValue("dc:description", out XmpValue _);
        // Retrieve the raw XMP packet for the report (byte[] -> string)
        byte[] rawPacket = validator.GetXmpMetadata();
        validator.Close();
        string embeddedXmp = Encoding.UTF8.GetString(rawPacket).Trim('\0', '\uFEFF', '\r', '\n', ' ');

        // ------------------------------------------------------------
        // 5. Write the validation report
        // ------------------------------------------------------------
        using (var writer = new StreamWriter(reportFile, false))
        {
            writer.WriteLine("XMP Metadata Validation Report");
            writer.WriteLine("------------------------------");
            writer.WriteLine($"PDF file: {outputPdf}");
            writer.WriteLine($"Validation result: {(isValid ? "Valid" : "Invalid")}");
            writer.WriteLine();
            writer.WriteLine("Embedded XMP Content:");
            writer.WriteLine(embeddedXmp);
        }

        Console.WriteLine($"XMP metadata embedded into '{outputPdf}' and report written to '{reportFile}'.");
    }
}
