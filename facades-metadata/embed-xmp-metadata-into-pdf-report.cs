// Embed and Validate XMP Metadata in PDF
//
// Shows how to load a PDF, create or load XMP metadata, validate it, generate a report, and embed
// the metadata back into the PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath   = "input.pdf";
        const string outputPdfPath  = "output_with_xmp.pdf";
        const string xmpFilePath    = "metadata.xmp";      // optional external XMP file
        const string reportPath     = "xmp_report.txt";

        // Verify input PDF exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document (core API) – this will be used to embed the XMP packet later
        Document pdfDoc = new Document(inputPdfPath);

        // Create a PdfXmpMetadata instance and bind it to the PDF (Facades API)
        PdfXmpMetadata xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPdfPath); // loads existing XMP if present, otherwise starts empty

        // ---------------------------------------------------------------------
        // Prepare XMP metadata
        // ---------------------------------------------------------------------
        byte[] rawPacket = null;
        if (File.Exists(xmpFilePath))
        {
            // Load raw XMP packet from external file – we will embed it later.
            rawPacket = File.ReadAllBytes(xmpFilePath);
        }
        else
        {
            // Add a few built‑in properties as a minimal example using string keys
            if (xmp.Contains("Title"))
                xmp.Remove("Title");
            xmp.Add("Title", "Sample PDF Title");

            if (xmp.Contains("CreatorTool"))
                xmp.Remove("CreatorTool");
            xmp.Add("CreatorTool", "Aspose.Pdf Example");

            // Custom namespace and property example
            xmp.RegisterNamespaceURI("ex", "http://example.com/ns/1.0/");
            xmp.Add("ex:Author", "John Doe");
        }

        // ---------------------------------------------------------------------
        // Validation (simple – check that a packet can be retrieved)
        // ---------------------------------------------------------------------
        byte[] packet = rawPacket ?? xmp.GetXmpMetadata();
        bool isValid = packet != null && packet.Length > 0;

        // ---------------------------------------------------------------------
        // Write validation report
        // ---------------------------------------------------------------------
        using (StreamWriter writer = new StreamWriter(reportPath, false, Encoding.UTF8))
        {
            writer.WriteLine("XMP Metadata Validation Report");
            writer.WriteLine($"Timestamp: {DateTime.UtcNow:u}");
            writer.WriteLine($"Input PDF: {inputPdfPath}");
            writer.WriteLine($"XMP Source: {(File.Exists(xmpFilePath) ? xmpFilePath : "generated inline")}");
            writer.WriteLine($"Validation Result: {(isValid ? "Valid" : "Invalid")}");
            writer.WriteLine();
            writer.WriteLine("Embedded XMP Content (raw packet):");
            writer.WriteLine(Encoding.UTF8.GetString(packet));
        }

        // ---------------------------------------------------------------------
        // Embed XMP metadata into the PDF (core API)
        // ---------------------------------------------------------------------
        using (MemoryStream ms = new MemoryStream(packet))
        {
            pdfDoc.SetXmpMetadata(ms);
        }
        pdfDoc.Save(outputPdfPath);

        // Close the facade object (good practice)
        xmp.Close();

        Console.WriteLine($"XMP metadata embedded into '{outputPdfPath}'.");
        Console.WriteLine($"Validation report written to '{reportPath}'.");
    }
}
