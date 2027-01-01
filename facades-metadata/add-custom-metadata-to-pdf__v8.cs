// Add Custom Metadata to PDF and Export Custom Entries
//
// Shows how to add or update a custom metadata field in a PDF using PdfFileInfo, then read all
// custom XMP metadata entries with PdfXmpMetadata and write them to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // PdfFileInfo, PdfXmpMetadata, XmpValue are in this namespace

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string metaOutput = "RevisionMeta.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // ---------------------------------------------------------------------
        // 1. Add / update a custom metadata entry using PdfFileInfo (facade API)
        // ---------------------------------------------------------------------
        var pdfInfo = new PdfFileInfo(inputPdf);
        pdfInfo.SetMetaInfo("Revision", "3");
        pdfInfo.Save(inputPdf);
        pdfInfo.Close();

        // ---------------------------------------------------------------------
        // 2. Read *all* custom metadata entries via the XMP API.
        //    PdfFileInfo does NOT expose a GetMetaInfoNames method, therefore we
        //    bind the PDF with PdfXmpMetadata and enumerate its Keys.
        // ---------------------------------------------------------------------
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPdf);

        using (var writer = new StreamWriter(metaOutput, false))
        {
            foreach (string key in xmp.Keys)
            {
                // Only write custom entries (those that contain a namespace prefix).
                // Built‑in XMP properties also appear here, but the task only asked for
                // "custom" entries, which are typically stored with a prefix.
                if (!key.Contains(":"))
                    continue;

                if (xmp.TryGetValue(key, out XmpValue value))
                {
                    writer.WriteLine($"{key} = {value.ToStringValue()}");
                }
            }
        }

        xmp.Close();
        Console.WriteLine($"Custom metadata written to '{metaOutput}'.");
    }
}
