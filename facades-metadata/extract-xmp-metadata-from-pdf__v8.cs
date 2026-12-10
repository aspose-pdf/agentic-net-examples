// Extract XMP Metadata from PDF
//
// Demonstrates how to bind to a PDF, retrieve its XMP packet, parse the XML and write all leaf
// metadata properties to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputMetadataPath = "metadata.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Bind the XMP metadata facade to the PDF file
            var xmp = new PdfXmpMetadata();
            xmp.BindPdf(inputPdfPath);

            // Retrieve the raw XMP packet (byte[])
            byte[] packet = xmp.GetXmpMetadata();

            // Convert to a clean XML string (remove possible null/UTF‑8 BOM characters)
            string xmlString = Encoding.UTF8.GetString(packet).Trim('\0', '﻿', ' ', '\r', '\n');

            // Parse the XML and build a simple key/value dictionary of leaf elements
            var properties = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(xmlString))
            {
                XDocument xml = XDocument.Parse(xmlString);
                foreach (XElement element in xml.Descendants())
                {
                    if (!element.HasElements) // leaf node
                    {
                        properties[element.Name.LocalName] = element.Value;
                    }
                }
            }

            // Write the extracted properties to the output file
            using (var writer = new StreamWriter(outputMetadataPath))
            {
                foreach (var kvp in properties)
                {
                    writer.WriteLine($"{kvp.Key} = {kvp.Value}");
                }
            }

            Console.WriteLine($"XMP metadata extracted to '{outputMetadataPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
