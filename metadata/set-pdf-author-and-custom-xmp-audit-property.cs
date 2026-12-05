using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "AuthorAuditFalse.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Set the Author metadata
            doc.Info.Author = "Editor Team";

            // Register a custom XMP namespace and set the audit:reviewed property to "false"
            const string auditPrefix = "audit";
            const string auditNamespace = "http://ns.adobe.com/audit/1.0/";
            doc.Metadata.RegisterNamespaceUri(auditPrefix, auditNamespace);
            doc.Metadata[$"{auditPrefix}:reviewed"] = "false";

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved as '{outputPath}'.");
    }
}
